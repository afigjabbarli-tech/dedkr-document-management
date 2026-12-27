using DEDKR.DocumentManagement.WebAPI.Models.File;
using DEDKR.DocumentManagement.WebAPI.Options.File;
using DEDKR.DocumentManagement.WebAPI.Services.Infrastructure.Contracts;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace DEDKR.DocumentManagement.WebAPI.Services.Infrastructure.Implementations
{
    public class FileTypeResolver : IFileTypeResolver
    {
        private readonly IOptionsMonitor<FileCategoryOptions> _options;

        public FileTypeResolver(
            IOptionsMonitor<FileCategoryOptions> options)
        {
            _options = options;
        }

        public FileTypeResult? Resolve(IFormFile file)
        {
            ArgumentNullException.ThrowIfNull(file);

            return Resolve(
                file.FileName,
                file.ContentType);
        }

        public FileTypeResult? Resolve(
            string fileName,
            string contentType)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(contentType))
            {
                return null;
            }

            if (!MediaTypeHeaderValue.TryParse(
                    contentType,
                    out var mediaType) ||
                string.IsNullOrWhiteSpace(mediaType.MediaType))
            {
                return null;
            }

            fileName = fileName.Trim();

            contentType = mediaType.MediaType
                .ToLowerInvariant();

            var categories =
                _options.CurrentValue.FileCategories;

            string? extension = categories
                .Values
                .SelectMany(formats => formats)
                .SelectMany(format => format.Extensions)
                .Where(ext =>
                    !string.IsNullOrWhiteSpace(ext) &&
                    fileName.EndsWith(
                        ext,
                        StringComparison.OrdinalIgnoreCase))
                .MaxBy(ext => ext.Length);

            if (extension is null)
            {
                return null;
            }

            foreach (var category in categories)
            {
                foreach (var format in category.Value)
                {
                    bool extensionMatches =
                        format.Extensions.Contains(
                            extension,
                            StringComparer.OrdinalIgnoreCase);

                    if (!extensionMatches)
                    {
                        continue;
                    }

                    bool contentTypeMatches =
                        format.ContentTypes.Contains(
                            contentType,
                            StringComparer.OrdinalIgnoreCase);

                    if (!contentTypeMatches)
                    {
                        continue;
                    }

                    return new FileTypeResult
                    {
                        Category = category.Key,
                        Format = format.Name,
                        Extension = extension.ToLowerInvariant(),
                        ContentType = contentType
                    };
                }
            }

            return null;
        }
    }
}
