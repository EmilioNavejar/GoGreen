using Microsoft.AspNetCore.Mvc;
using Restaurant.Application.Interfaces;

namespace Restaurant.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadsController : ControllerBase
    {
        private readonly IFileStorageService _fileStorageService;

        public UploadsController(IFileStorageService fileStorageService)
        {
            _fileStorageService = fileStorageService;
        }

        [HttpPost]
        public async Task<ActionResult<string>> Upload(IFormFile file)
        {
            if(file == null || file.Length == 0)
            {
                return BadRequest("No se ha enviado ningun archivo");
            }

            var url = await _fileStorageService.SaveFileAsync(file);
            return Ok(new {url = url});
        }




    }
}