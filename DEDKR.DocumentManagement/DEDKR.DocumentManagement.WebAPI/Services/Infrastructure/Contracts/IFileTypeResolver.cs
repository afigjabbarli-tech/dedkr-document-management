using DEDKR.DocumentManagement.WebAPI.Models.File;

namespace DEDKR.DocumentManagement.WebAPI.Services.Infrastructure.Contracts
{
    public interface IFileTypeResolver
    {
        FileTypeResult? Resolve(IFormFile file);

        FileTypeResult? Resolve(
            string fileName,
            string contentType);
    }
}
