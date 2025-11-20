using API.Extentions;
using Application;
using Application.DTO;
using Application.Interfaces.Service;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> GenerateToken(LoginRequest request)
        {
            string code = request.Code;
            try
            {
                LoginRespone token = await authService.GenerateToken(code);
                return BaseResponse<LoginRespone>.SuccessReturn(token).ToActionResult();
            }
            catch (UnauthorizedAccessException)
            {
                return BaseResponse<string>.Unauthorized().ToActionResult();
            }
            catch (Exception ex)
            {
                return BaseResponse<string>.InternalServerError(ex.Message).ToActionResult();
            }
        }
    }
}
