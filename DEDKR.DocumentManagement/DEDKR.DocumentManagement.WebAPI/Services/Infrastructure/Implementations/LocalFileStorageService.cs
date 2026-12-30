using DEDKR.DocumentManagement.WebAPI.Constants;
using DEDKR.DocumentManagement.WebAPI.Converters;
using DEDKR.DocumentManagement.WebAPI.Enums;
using DEDKR.DocumentManagement.WebAPI.Models.File;
using DEDKR.DocumentManagement.WebAPI.Options.File;
using DEDKR.DocumentManagement.WebAPI.Services.Infrastructure.Contracts;
using Microsoft.Extensions.Options;
using System.Buffers;
using System.Security.Cryptography;

namespace DEDKR.DocumentManagement.WebAPI.Services.Infrastructure.Implementations
{
    public sealed class LocalFileStorageService : IFileStorageService
    {
        private const int BufferSize = 64 * 1024;
        private const int MaxFileNameAttempts = 32;
        private const int MaxTemporaryFileAttempts = 8;
        private const int MaxDirectorySegmentLength = 120;
        private const int MaxFileNameComponentLength = 255;

        private const string UppercaseLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string LowercaseLetters = "abcdefghijklmnopqrstuvwxyz";
        private const string Digits = "0123456789";

        private static readonly char[] InvalidOriginalFileNameCharacters =
        [
            '<', '>', ':', '"', '/', '\\', '|', '?', '*'
        ];

        private readonly string _rootPath;
        private readonly string _baseUrl;
        private readonly int _maxOriginalFileNameLength;
        private readonly bool _flushToDisk;
        private readonly ILogger<LocalFileStorageService> _logger;

        public LocalFileStorageService(
            IWebHostEnvironment environment,
            IOptions<FileStorageOptions> options,
            ILogger<LocalFileStorageService> logger)
        {
            ArgumentNullException.ThrowIfNull(environment);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(logger);

            _logger = logger;

            var storageOptions = options.Value;

            if (storageOptions.MaxOriginalFileNameLength is < 1 or > 1024)
            {
                throw new InvalidOperationException(
                    "Invalid original file name limit!");
            }

            if (!Uri.TryCreate(
                    storageOptions.BaseUrl,
                    UriKind.Absolute,
                    out var baseUri) ||
                (baseUri.Scheme != Uri.UriSchemeHttps &&
                 baseUri.Scheme != Uri.UriSchemeHttp) ||
                !string.IsNullOrEmpty(baseUri.Query) ||
                !string.IsNullOrEmpty(baseUri.Fragment) ||
                !string.IsNullOrEmpty(baseUri.UserInfo))
            {
                throw new InvalidOperationException(
                    "File storage base URL is invalid!");
            }

            _baseUrl = baseUri.AbsoluteUri.TrimEnd('/');

            _maxOriginalFileNameLength =
                storageOptions.MaxOriginalFileNameLength;

            _flushToDisk = storageOptions.FlushToDisk;

            string rootDirectoryName = ValidateDirectorySegment(
                storageOptions.RootDirectoryName);

            string webRootPath = GetWebRootPath(environment);

            _rootPath = Path.GetFullPath(
                Path.Combine(webRootPath, rootDirectoryName));

            EnsureDirectoryExistsWithoutLinks(_rootPath);
        }

        public async Task<FileUploadResult> SaveAsync(
            FileUploadParameters parameters,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // 1. Validate infrastructure parameters. Size/extension policy runs upstream.
            ValidateParameters(parameters);

            // 2. Reuse the FileTypeResolver result produced upstream.
            // Do not resolve file type, MIME type or allowed extensions again.
            string originalFileName = GetOriginalFileName(
                parameters.File.FileName);

            FileTypeResult fileType = parameters.ResolvedFileType;

            // Both values are trusted upstream metadata, not revalidated here.
            string extension = fileType.Extension;
            string contentType = fileType.ContentType;

            // Generate the first candidate before creating or writing a file.
            // Only the complete physical filename is checked.
            string fileName = BuildStoredFileName(
                parameters.GeneratedFileNameLength, extension);

            // 3. Build, validate and create the destination directory.
            string directoryPath = BuildFullDirectoryPath(
                parameters.FileCategory,
                parameters.FileOwnerType,
                parameters.FilePurpose);

            EnsureDirectoryExistsWithoutLinks(directoryPath);

            string? temporaryFilePath = null;

            try
            {
                // 4. Reserve a staging file in the SAME directory so that
                // publication is a same-filesystem, no-overwrite move.
                // This entire storage directory must be excluded from HTTP
                // static-file serving, including staging files.
                cancellationToken.ThrowIfCancellationRequested();
                var temporaryFile = CreateTemporaryFile(directoryPath);
                temporaryFilePath = temporaryFile.Path;

                long sizeBytes;
                string checksum;

                // 5. Stream data and calculate SHA-256 in a single pass.
                // File type and business size rules are validated upstream.
                await using (var fileStream = temporaryFile.Stream)
                {
                    (sizeBytes, checksum) = await WriteFileAsync(
                        parameters.File, fileStream, cancellationToken);
                }

                // 6. Publish only after writing and checksum calculation succeed.
                // File.Move(overwrite: false) is authoritative for uniqueness.
                for (int attempt = 0; attempt < MaxFileNameAttempts; attempt++)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (attempt > 0)
                    {
                        fileName = BuildStoredFileName(
                            parameters.GeneratedFileNameLength, extension);
                    }

                    string fullFilePath = Path.Combine(directoryPath, fileName);

                    string storageKey = BuildStorageKey(fullFilePath);

                    // Build the result BEFORE commit so ordinary result
                    // construction cannot fail after the file becomes final.
                    var result = new FileUploadResult
                    {
                        OriginalFileName = originalFileName,
                        StoredFileName = fileName,
                        StorageKey = storageKey,
                        ContentType = contentType,
                        Extension = extension,
                        SizeBytes = sizeBytes,
                        Checksum = checksum
                    };

                    try
                    {
                        File.Move(
                            temporaryFilePath,
                            fullFilePath,
                            overwrite: false);
                    }
                    catch (IOException)
                        when (File.Exists(fullFilePath) ||
                              Directory.Exists(fullFilePath))
                    {
                        // Another request won this name; retain staged data
                        // and try a new name instead of uploading it again.
                        continue;
                    }

                    // Commit completed. No cancellation check after commit.
                    temporaryFilePath = null;
                    return result;
                }

                throw new IOException(
                    "Unikal fayl adı yaratmaq mümkün olmadı!");
            }
            finally
            {
                // Never delete the final file or another request's temp file.
                if (temporaryFilePath is not null)
                    TryDeleteTemporaryFile(temporaryFilePath);
            }
        }

        public Task DeleteAsync(
            string storageKey,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // 1. Faylın fiziki yolunu müəyyən edirik.
            string fullFilePath = ResolveFullFilePath(storageKey);

            try
            {
                // 2. Faylın yerləşdiyi qovluqların təhlükəsizliyini yoxlayırıq.
                EnsureFileDirectoryIsSafe(fullFilePath);

                // 3. Faylın atributlarını yoxlayırıq.
                FileAttributes attributes =
                    File.GetAttributes(fullFilePath);

                if ((attributes & FileAttributes.Directory) != 0)
                {
                    throw new InvalidOperationException(
                        "Təqdim edilmiş storage key fayla aid deyil!");
                }

                if ((attributes & FileAttributes.ReparsePoint) != 0)
                {
                    throw new InvalidOperationException(
                        "Simvolik linklərin silinməsinə icazə verilmir!");
                }

                // 4. Fiziki faylı silirik.
                cancellationToken.ThrowIfCancellationRequested();

                File.Delete(fullFilePath);
            }
            catch (FileNotFoundException)
            {
                // Fayl artıq mövcud deyil.
                // Əməliyyat uğurlu hesab edilir.
            }
            catch (DirectoryNotFoundException)
            {
                // Faylın yerləşdiyi qovluq artıq mövcud deyil.
                // Əməliyyat uğurlu hesab edilir.
            }

            return Task.CompletedTask;
        }

        private static void EnsureFileDirectoryIsSafe(
            string fullFilePath)
        {
            string directoryPath = Path.GetDirectoryName(fullFilePath)
                ?? throw new InvalidOperationException(
                    "Faylın yerləşdiyi qovluğu müəyyən etmək mümkün olmadı!");

            string root = Path.GetPathRoot(directoryPath)
                ?? throw new InvalidOperationException(
                    "Qovluğun root path məlumatı mövcud deyil!");

            string current = root;

            EnsureNotReparsePoint(current);

            string[] segments = directoryPath[root.Length..].Split(
                new[]
                {
            Path.DirectorySeparatorChar,
            Path.AltDirectorySeparatorChar
                },
                StringSplitOptions.RemoveEmptyEntries);

            foreach (string segment in segments)
            {
                current = Path.Combine(current, segment);

                EnsureNotReparsePoint(current);
            }
        }

        private string ResolveFullFilePath(string storageKey)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(storageKey);

            if (Path.IsPathRooted(storageKey))
            {
                throw new ArgumentException(
                    "Storage key nisbi fayl yolu olmalıdır!",
                    nameof(storageKey));
            }

            string[] segments = storageKey.Split('/');

            if (segments.Length != 4)
            {
                throw new ArgumentException(
                    "Storage key strukturu düzgün deyil!",
                    nameof(storageKey));
            }

            // Kateqoriya, sahib növü və istifadə məqsədi.
            for (int index = 0; index < segments.Length - 1; index++)
            {
                ValidateDirectorySegment(segments[index]);
            }

            string fileName = segments[^1];

            if (string.IsNullOrWhiteSpace(fileName) ||
                fileName.Length > MaxFileNameComponentLength ||
                fileName is "." or ".." ||
                fileName.EndsWith('.') ||
                fileName.StartsWith('.') ||
                fileName.Any(c => !(char.IsAsciiLetterOrDigit(c) ||
                                    c is '.' or '-' or '_')))
            {
                throw new ArgumentException(
                    "Storage key daxilində fayl adı düzgün deyil!",
                    nameof(storageKey));
            }

            string fullFilePath = Path.GetFullPath(
                Path.Combine(_rootPath, storageKey));

            // Storage root qovluğundan kənara çıxışı yoxlayırıq.
            _ = BuildStorageKey(fullFilePath);

            return fullFilePath;
        }

        public string GetPublicUrl(string storageKey)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(storageKey);

            if (Path.IsPathRooted(storageKey))
            {
                throw new ArgumentException(
                    "Storage key must be a relative path!",
                    nameof(storageKey));
            }

            string fullFilePath = Path.GetFullPath(
                Path.Combine(_rootPath, storageKey));

            string relativePath = BuildStorageKey(fullFilePath);

            string encodedPath = string.Join(
                "/",
                relativePath
                    .Split('/')
                    .Select(Uri.EscapeDataString));

            string rootDirectoryName = Path.GetFileName(_rootPath);

            return $"{_baseUrl}/{rootDirectoryName}/{encodedPath}";
        }

        private void ValidateParameters(FileUploadParameters parameters)
        {
            ArgumentNullException.ThrowIfNull(parameters);

            if (parameters.File is null)
            {
                throw new ArgumentNullException(
                    nameof(parameters.File),
                    "Yükləniləcək fayl təqdim edilməyib!");
            }

            ArgumentNullException.ThrowIfNull(parameters.ResolvedFileType);

            if (!Enum.IsDefined(parameters.FileCategory))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(parameters.FileCategory),
                    "Fayl kateqoriyası düzgün təyin edilməyib!");
            }

            if (!Enum.IsDefined(parameters.FileOwnerType))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(parameters.FileOwnerType),
                    "Fayl sahibinin növü düzgün təyin edilməyib!");
            }

            if (!Enum.IsDefined(parameters.FilePurpose))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(parameters.FilePurpose),
                    "Faylın istifadə məqsədi düzgün təyin edilməyib!");
            }

            if (parameters.GeneratedFileNameLength <= 0 ||
                parameters.GeneratedFileNameLength <
                    FileUploadConstants.MinGeneratedFileNameLength ||
                parameters.GeneratedFileNameLength >
                    FileUploadConstants.MaxGeneratedFileNameLength)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(parameters.GeneratedFileNameLength),
                    parameters.GeneratedFileNameLength,
                    "Generasiya edilən fayl adının uzunluğu " +
                    $"{FileUploadConstants.MinGeneratedFileNameLength} ilə " +
                    $"{FileUploadConstants.MaxGeneratedFileNameLength} " +
                    "simvol arasında olmalıdır.");
            }
        }

        private string GetOriginalFileName(string? suppliedFileName)
        {
            if (string.IsNullOrWhiteSpace(suppliedFileName))
                throw new ArgumentException("Fayl adı təqdim edilməyib!");

            // Browser-supplied paths are not filesystem locations.
            string name = Path.GetFileName(
                suppliedFileName.Replace('\\', '/'));

            if (string.IsNullOrWhiteSpace(name) ||
                name.Length > _maxOriginalFileNameLength ||
                name != name.Trim() ||
                name.EndsWith('.') ||
                name is "." or ".." ||
                name.IndexOfAny(InvalidOriginalFileNameCharacters) >= 0 ||
                name.Any(char.IsControl) ||
                name.Any(c => char.GetUnicodeCategory(c) ==
                    System.Globalization.UnicodeCategory.Format))
            {
                throw new ArgumentException(
                    "Orijinal fayl adı düzgün deyil!");
            }

            // Metadata only. HTML-encode it when displayed or logged.
            return name;
        }

        private static string BuildStoredFileName(
            byte generatedFileNameLength,
            string extension)
        {
            string fileName =
                GenerateUniqueFileIdentifier(generatedFileNameLength) +
                extension;

            // Check the FULL physical filename only. This protects the
            // destination path and OS filename limits; it is NOT extension,
            // format, MIME type or input file size validation.
            if (fileName.Length > MaxFileNameComponentLength ||
                fileName.EndsWith('.') ||
                fileName.Any(c => !(char.IsAsciiLetterOrDigit(c) ||
                                    c is '.' or '-' or '_')))
            {
                throw new InvalidOperationException(
                    "Generated physical filename is not a safe path component!");
            }

            // Prevent reserved Windows device filenames. Check the stem
            // before the first dot, not the file type or extension.
            int dotIndex = fileName.IndexOf('.');
            string stem = (dotIndex >= 0
                ? fileName[..dotIndex]
                : fileName).ToUpperInvariant();

            if (stem is "CON" or "PRN" or "AUX" or "NUL" ||
                (stem.Length == 4 &&
                 (stem.StartsWith("COM", StringComparison.Ordinal) ||
                  stem.StartsWith("LPT", StringComparison.Ordinal)) &&
                 stem[3] is >= '0' and <= '9'))
            {
                throw new InvalidOperationException(
                    "Generated physical filename is a reserved device name!");
            }

            return fileName;
        }

        private async Task<(long SizeBytes, string Checksum)> WriteFileAsync(
            IFormFile file,
            FileStream destination,
            CancellationToken cancellationToken)
        {
            await using var source = file.OpenReadStream();

            using var hash = IncrementalHash.CreateHash(
                HashAlgorithmName.SHA256);

            byte[] buffer = ArrayPool<byte>.Shared.Rent(BufferSize);

            long total = 0;

            try
            {
                int bytesRead;

                while ((bytesRead = await source.ReadAsync(
                    buffer.AsMemory(0, BufferSize),
                    cancellationToken)) != 0)
                {
                    await destination.WriteAsync(
                        buffer.AsMemory(0, bytesRead), cancellationToken);

                    hash.AppendData(buffer, 0, bytesRead);

                    total = checked(total + bytesRead);
                }

                // Count actual bytes written only; do not inspect or compare
                // IFormFile.Length, and do not impose any business size rule.
                cancellationToken.ThrowIfCancellationRequested();

                if (_flushToDisk)
                {
                    // Flush(true) includes the buffered write. No redundant
                    // FlushAsync before the disk-level flush.
                    destination.Flush(flushToDisk: true);
                }
                else
                {
                    await destination.FlushAsync(cancellationToken);
                }

                cancellationToken.ThrowIfCancellationRequested();

                return (
                    total,
                    Convert.ToHexString(hash.GetHashAndReset())
                        .ToLowerInvariant());
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer, clearArray: true);
            }
        }

        private static (string Path, FileStream Stream) CreateTemporaryFile(
            string directoryPath)
        {
            for (int attempt = 0; attempt < MaxTemporaryFileAttempts; attempt++)
            {
                string path = Path.Combine(
                    directoryPath, $".upload-{Guid.NewGuid():N}.tmp");

                try
                {
                    var streamOptions = new FileStreamOptions
                    {
                        Mode = FileMode.CreateNew,
                        Access = FileAccess.Write,
                        Share = FileShare.None,
                        BufferSize = BufferSize,
                        Options = FileOptions.Asynchronous |
                                  FileOptions.SequentialScan
                    };

                    if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
                    {
                        // The final rename preserves the staged file's mode.
                        streamOptions.UnixCreateMode =
                            UnixFileMode.UserRead | UnixFileMode.UserWrite;
                    }

                    var stream = new FileStream(path, streamOptions);

                    return (path, stream);
                }
                catch (IOException)
                    when (File.Exists(path) || Directory.Exists(path))
                {
                    // Collision, never overwrite or delete that existing path.
                }
            }

            throw new IOException("Müvəqqəti fayl yaratmaq mümkün olmadı!");
        }

        private static string GenerateUniqueFileIdentifier(
            byte generatedFileNameLength)
        {
            // Preserve the original uppercase -> lowercase -> digit pattern.
            return string.Create(
                (int)generatedFileNameLength,
                0,
                static (span, _) =>
                {
                    for (int index = 0; index < span.Length; index++)
                    {
                        string alphabet = (index % 3) switch
                        {
                            0 => UppercaseLetters,
                            1 => LowercaseLetters,
                            _ => Digits
                        };

                        span[index] = alphabet[
                            RandomNumberGenerator.GetInt32(alphabet.Length)];
                    }
                });
        }

        private string BuildFullDirectoryPath(
            FileCategory fileCategory,
            FileOwnerType fileOwnerType,
            FilePurpose filePurpose)
        {
            string category = ValidateDirectorySegment(
                fileCategory.ToFolderName());

            string owner = ValidateDirectorySegment(
                fileOwnerType.ToFolderName());

            string purpose = ValidateDirectorySegment(
                filePurpose.ToFolderName());

            string path = Path.GetFullPath(
                Path.Combine(_rootPath, category, owner, purpose));

            _ = BuildStorageKey(path);

            return path;
        }

        private string BuildStorageKey(string fullPath)
        {
            string relative = Path.GetRelativePath(
                _rootPath, Path.GetFullPath(fullPath));

            if (Path.IsPathRooted(relative) ||
                relative is "." or ".." ||
                relative.StartsWith(".." + Path.DirectorySeparatorChar,
                    StringComparison.Ordinal) ||
                relative.StartsWith(".." + Path.AltDirectorySeparatorChar,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Storage root path cannot be escaped!");
            }

            return relative.Replace('\\', '/');
        }

        private static string GetWebRootPath(IWebHostEnvironment environment)
        {
            string? path = environment.WebRootPath;

            if (string.IsNullOrWhiteSpace(path))
            {
                if (string.IsNullOrWhiteSpace(environment.ContentRootPath) ||
                    !Path.IsPathFullyQualified(environment.ContentRootPath))
                {
                    throw new InvalidOperationException(
                        "Content root must be an absolute path!");
                }

                path = Path.Combine(environment.ContentRootPath, "wwwroot");
            }

            if (!Path.IsPathFullyQualified(path))
                throw new InvalidOperationException(
                    "Web root must be an absolute path!");

            return Path.GetFullPath(path);
        }

        private static string ValidateDirectorySegment(string? segment)
        {
            // A portable single path component; reject traversal, separators,
            // drive syntax, alternate streams, device names and trailing dots.
            if (string.IsNullOrWhiteSpace(segment) ||
                segment.Length > MaxDirectorySegmentLength ||
                segment.Any(c => !(
                    c is >= 'A' and <= 'Z' ||
                    c is >= 'a' and <= 'z' ||
                    c is >= '0' and <= '9' ||
                    c is '-' or '_')))
            {
                throw new InvalidOperationException(
                    "Invalid file storage directory segment!");
            }

            string upper = segment.ToUpperInvariant();

            if (upper is "CON" or "PRN" or "AUX" or "NUL" ||
                (upper.Length == 4 &&
                 (upper.StartsWith("COM", StringComparison.Ordinal) ||
                  upper.StartsWith("LPT", StringComparison.Ordinal)) &&
                 upper[3] is >= '0' and <= '9'))
            {
                throw new InvalidOperationException(
                    "Reserved directory name is not allowed!");
            }

            return segment;
        }

        private static void EnsureDirectoryExistsWithoutLinks(string fullPath)
        {
            fullPath = Path.GetFullPath(fullPath);

            string root = Path.GetPathRoot(fullPath) ??
                throw new InvalidOperationException(
                    "Directory root is missing!");

            string current = root;

            // Check every component before creating descendants. Filesystem
            // ACLs must also prevent untrusted local users changing directories
            // between these checks and file creation.
            EnsureNotReparsePoint(current);

            string[] segments = fullPath[root.Length..].Split(
                new[]
                {
                    Path.DirectorySeparatorChar,
                    Path.AltDirectorySeparatorChar
                },
                StringSplitOptions.RemoveEmptyEntries);

            foreach (string segment in segments)
            {
                current = Path.Combine(current, segment);

                if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
                {
                    // Only newly created directories are affected.
                    Directory.CreateDirectory(
                        current,
                        UnixFileMode.UserRead |
                        UnixFileMode.UserWrite |
                        UnixFileMode.UserExecute);
                }
                else
                {
                    Directory.CreateDirectory(current);
                }

                EnsureNotReparsePoint(current);
            }
        }

        private static void EnsureNotReparsePoint(string path)
        {
            FileAttributes attributes = File.GetAttributes(path);

            if ((attributes & FileAttributes.Directory) == 0 ||
                (attributes & FileAttributes.ReparsePoint) != 0)
            {
                throw new IOException(
                    "Storage directory cannot be a link or reparse point!");
            }
        }

        private void TryDeleteTemporaryFile(string path)
        {
            try
            {
                // File.Delete is a no-op when the file does not exist.
                File.Delete(path);
            }
            catch (Exception exception)
                when (exception is IOException or UnauthorizedAccessException)
            {
                // Do not mask the original exception/cancellation.
                _logger.LogWarning(
                    exception,
                    "Failed to remove temporary upload {TemporaryFile}",
                    Path.GetFileName(path));
            }
        }
    }
}
