using Restaurant.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

namespace Restaurant.Infrastructure.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LocalFileStorageService(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _env = env;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> SaveFileAsync(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{extension}";
            var folder = Path.Combine(_env.WebRootPath,"uploads");
            if(!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            var route = Path.Combine(folder,fileName);

            using(var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                await File.WriteAllBytesAsync(route,memoryStream.ToArray());
            }

            var request = _httpContextAccessor.HttpContext!.Request;
            var url = $"{request.Scheme}://{request.Host}";
            var dbUrl = Path.Combine(url,"uploads",fileName).Replace("\\","/");

            return dbUrl;


        }
    }
}