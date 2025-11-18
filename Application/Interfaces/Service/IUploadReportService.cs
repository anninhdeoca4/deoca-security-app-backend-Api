using Microsoft.AspNetCore.Http;

namespace Application.Interfaces.Service
{
    public interface IUploadImageService
    {
        Task<BaseResponse<string>> UploadImageAsync(IFormFile image, string folder = "default");
    }
}
