using API.Extentions;
using Application;
using Application.DTO;
using Application.Interfaces.Service;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]/monthly")]
[ApiController]
public class AttendanceController(IAttendanceLogService attendanceLogService) : ControllerBase
{
    [HttpGet("{year:int}/{month:int}")]
    public async Task<IActionResult> GetMonthlySummary([FromRoute] int year, [FromRoute] int month)
    {
        if (month < 1 || month > 12)
            return BadRequest("Month must be between 1 and 12");
        try
        {
            IEnumerable<AttendanceLogDashboardDto> data = await attendanceLogService.GetAttendanceLogs(month, year);
            return BaseResponse<IEnumerable<AttendanceLogDashboardDto>>.SuccessReturn(data).ToActionResult();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpGet("{year:int}/{month:int}/detail/{msnv}")]
    public async Task<IActionResult> GetEmployeeDetail(int year, int month, string msnv)
    {
        AttendanceLogDetailDto? detail = await attendanceLogService.GetEmployeeMonthlyDetailAsync(msnv, year, month);
        return BaseResponse<AttendanceLogDetailDto>.SuccessReturn(detail ?? new()).ToActionResult();
    }
}