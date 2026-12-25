using DEDKR.DocumentManagement.WebAPI.Converters;
using DEDKR.DocumentManagement.WebAPI.Enums;
using DEDKR.DocumentManagement.WebAPI.Models.File;
using DEDKR.DocumentManagement.WebAPI.Services.Infrastructure.Contracts;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DEDKR.DocumentManagement.WebAPI.Controllers
{
    [Route("api/v1/files")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IFileStorageService _fileStorageService;
        private readonly IFileTypeResolver _fileTypeResolver;

        public FileController(
            IFileStorageService fileStorageService,
            IFileTypeResolver fileTypeResolver)
        {
            _fileStorageService = fileStorageService;
            _fileTypeResolver = fileTypeResolver;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload(
            [FromForm] FileUploadTestDTO dto,
            CancellationToken cancellationToken)
        {
            FileTypeResult? fileType = _fileTypeResolver.Resolve(dto.file);

            if (fileType is null)
            {
                return BadRequest("Faylın formatı dəstəklənmir!");
            }

            if (!Enum.IsDefined(dto.file_category))
            {
                return BadRequest("Fayl kateqoriyası düzgün deyil!");
            }

            if (!string.Equals(
                    fileType.Category,
                    dto.file_category.ToString(),
                    StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(
                    fileType.Category,
                    dto.file_category.ToFolderName(),
                    StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(
                    "Faylın formatı seçilmiş kateqoriyaya uyğun deyil!");
            }

            var parameters = new FileUploadParameters
            {
                File = dto.file,
                FileCategory = dto.file_category,
                FileOwnerType = dto.file_owner_type,
                FilePurpose = dto.file_purpose,
                GeneratedFileNameLength = dto.generated_file_name_length,
                ResolvedFileType = fileType
            };

            FileUploadResult result =
                await _fileStorageService.SaveAsync(
                    parameters,
                    cancellationToken);

            return Ok(result);
        }
    }

    public class FileUploadTestDTO
    {
        [Required]
        public IFormFile file { get; set; } = null!;

        public FileCategory file_category { get; set; }

        public FileOwnerType file_owner_type { get; set; }

        public FilePurpose file_purpose { get; set; }

        public byte generated_file_name_length { get; set; } = 32;
    }
}