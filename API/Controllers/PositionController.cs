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
    public class PositionController : ControllerBase
    {
        private readonly IPositionRepository _positionRepository;

        public PositionController(IPositionRepository positionRepository)
        {
            _positionRepository = positionRepository;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllPositions()
        {
            var positions = await _positionRepository.GetsAsync();
            return BaseResponse<IEnumerable<Position>>.SuccessReturn(positions).ToActionResult();
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreatePosition(CreatePositionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return BaseResponse<string>.BadRequest("Tên chức vụ không được để trống").ToActionResult();
            }

            var newPosition = new Position
            {
                Name = request.Name // Không set Id, EF sẽ auto generate
            };

            await _positionRepository.CreateAsync(newPosition);

            return BaseResponse<string>.SuccessReturn("Tạo mới thành công").ToActionResult();
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdatePosition(UpdatePositionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name) || request.Id == null)
            {
                return BaseResponse<string>.BadRequest("Tên chức vụ và Id không được để trống").ToActionResult();
            }

            try
            {
                var updatedPosition = new Position
                {
                    Id = request.Id,
                    Name = request.Name
                };

                await _positionRepository.UpdateAsync(request.Id, updatedPosition);

                return BaseResponse<string>.SuccessReturn("Cập nhật chức vụ thành công").ToActionResult();
            }
            catch (Exception ex)
            {
                return BaseResponse<string>.InternalServerError(ex.Message).ToActionResult();
            }
        }
        [HttpDelete("delete-by-id/{id:int}")]
        public async Task<IActionResult> DeletePosition(int id)
        {
            if (id <= 0)
            {
                return BaseResponse<string>.BadRequest("Id không hợp lệ").ToActionResult();
            }

            try
            {
                await _positionRepository.DeleteByIdAsync(id);
                return BaseResponse<string>.SuccessReturn("Xóa chức vụ thành công").ToActionResult();
            }
            catch (Exception ex)
            {
                return BaseResponse<string>.InternalServerError(ex.Message).ToActionResult();
            }
        }
    }
}
