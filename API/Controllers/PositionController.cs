using API.Extentions;
using Application;
using Application.DTO;
using Infrastructure.Entities;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionController(IPositionRepository positionRepository) : ControllerBase
    {
        [HttpGet("get-all-position")]
        public async Task<IActionResult> GetsPosition()
        {
            var positions = await positionRepository.GetsAsync();
            return BaseResponse<IEnumerable<Position>>.SuccessReturn(positions).ToActionResult();
        }
        [HttpPost("create_position")]
        public async Task<IActionResult> CreateNewPosition(CreatePositionRequest request)
        {
            if (String.IsNullOrEmpty(request.Name))
            {
                return BaseResponse<string>.BadRequest("Tên chức vụ không được để trống").ToActionResult();
            }
            await positionRepository.Create(new Position { Name = request.Name, Id = 0 });
            return BaseResponse<string>.SuccessReturn("Tạo mới thành công").ToActionResult();
        }
        [HttpPut("update_position")]
        public async Task<IActionResult> UpdateExitedPosition(UpdatePositionRequest request)
        {
            if (String.IsNullOrEmpty(request.Name) && request.Id == null)
            {
                return BaseResponse<string>.BadRequest("Tên chức vụ và Id không được để trống").ToActionResult();
            }
            try
            {
                await positionRepository.UpdateAsync(
                request.Id,
                new Position { Name = request.Name, Id = 0 }

            );
                return BaseResponse<string>.SuccessReturn("Update chức vụ thành công thành công").ToActionResult();
            }
            catch (System.Exception e)
            {
                return BaseResponse<string>.InternalServerError(e.Message).ToActionResult();
                throw;
            }
        }
    }
}
