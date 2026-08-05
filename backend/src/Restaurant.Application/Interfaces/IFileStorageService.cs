using Microsoft.AspNetCore.Http;

namespace Restaurant.Application.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(IFormFile file);
    }
}