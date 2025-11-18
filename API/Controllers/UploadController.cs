using API.Extentions;
using Application;
using Application.Interfaces.Service;
using Microsoft.AspNetCore.Mvc;
using Minio;
using Minio.DataModel.Args;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController(IUploadImageService uploadImageService) : ControllerBase
    {
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile image)
        {
            var response = await uploadImageService.UploadImageAsync(image);
            return response.ToActionResult();
        }
    }
}
