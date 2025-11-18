using API.Extentions;
using Application;
using Application.DTO;
using Application.Interfaces.Service;
using Application.Services;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using System.Drawing;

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
    [HttpGet("export-full")]
    public async Task<IActionResult> ExportFullAttendance(int month, int year)
    {
        var data = await attendanceLogService.GetAllEmployeeMonthlyDetailForExcelAsync(month, year);

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add($"Chấm công {month:00}-{year}");

        // Header chính
        ws.Cell(1, 1).Value = "TT";
        ws.Cell(1, 2).Value = "MS HT";
        ws.Cell(1, 3).Value = "MSNV";
        ws.Cell(1, 4).Value = "HỌ TÊN";
        ws.Cell(1, 5).Value = "CHỨC VỤ";
        ws.Cell(1, 6).Value = "PHÒNG BAN/MỤC TIÊU";
        ws.Cell(1, 7).Value = "KV";


        int col = 10;
        for (int d = 1; d <= 31; d++) ws.Cell(1, col++).Value = d.ToString("D2");

        ws.Cell(1, col).Value = "TỔNG CÔNG";

        var headerRange = ws.Range(1, 1, 1, col);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Nhóm theo khu vực + chèn dòng header nhóm
        var grouped = data.GroupBy(x => x.KhuVuc).OrderBy(g => g.Key);
        int row = 2;

        foreach (var group in grouped)
        {
            if (!string.IsNullOrEmpty(group.Key))
            {
                // Dòng header nhóm (xanh dương)
                ws.Cell(row, 1).Value = group.Key == "HCM" ? "I - KHU VỰC TP.HCM" :
                                       group.Key == "HN" ? "II - KHU VỰC HÀ NỘI" :
                                       group.Key == "DN" ? "III - KHU VỰC ĐÀ NẴNG" : group.Key;

                ws.Range(row, 1, row, col).Merge();
                ws.Range(row, 1, row, col).Style.Font.Bold = true;
                ws.Range(row, 1, row, col).Style.Fill.BackgroundColor = XLColor.FromHtml("#CFE2F3");
                ws.Range(row, 1, row, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                row++;
            }

            int sttInGroup = 1;
            foreach (var item in group.OrderBy(x => x.MSNV))
            {
                ws.Cell(row, 1).Value = sttInGroup++;
                ws.Cell(row, 2).Value = item.MSHT;
                ws.Cell(row, 3).Value = item.MSNV;
                ws.Cell(row, 4).Value = item.HoTen;
                ws.Cell(row, 5).Value = item.ChucVu;
                ws.Cell(row, 6).Value = item.PhongBan;
                ws.Cell(row, 7).Value = item.KhuVuc;
                ws.Cell(row, 8).Value = item.NgayVaoCongTy;
                ws.Cell(row, 9).Value = item.NghiViec;

                for (int d = 0; d < 31; d++)
                    ws.Cell(row, 10 + d).Value = item.DailyStatus[d];

                ws.Cell(row, 10 + 31).Value = item.TongCong;

                row++;
            }
        }

        ws.Columns().AdjustToContents();
        ws.Rows().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"ChamCong_{month:00}_{year}.xlsx");
    }
}