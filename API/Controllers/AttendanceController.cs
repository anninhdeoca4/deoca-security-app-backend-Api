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

        // Header cố định
        ws.Cell(1, 1).Value = "TT";
        ws.Cell(1, 2).Value = "MSNV";
        ws.Cell(1, 3).Value = "HỌ TÊN";
        ws.Cell(1, 4).Value = "CHỨC VỤ";
        ws.Cell(1, 5).Value = "PHÒNG BAN/MỤC TIÊU";
        ws.Cell(1, 6).Value = "KV";

        int daysInMonth = DateTime.DaysInMonth(year, month);

        int startCol = 7;
        int col = startCol;

        // ===== HÀNG 1: NGÀY =====
        for (int d = 1; d <= daysInMonth; d++)
            ws.Cell(1, col++).Value = d.ToString("00");

        // Cột tổng công & tổng thời gian
        ws.Cell(1, col).Value = "TỔNG CÔNG";
        ws.Cell(1, col + 1).Value = "TỔNG THỜI GIAN";

        // ===== HÀNG 2: THỨ =====
        col = startCol;
        for (int d = 1; d <= daysInMonth; d++)
        {
            var date = new DateTime(year, month, d);

            // Lấy thứ dạng T2, T3, T4...
            string thu = date.DayOfWeek switch
            {
                DayOfWeek.Monday => "T2",
                DayOfWeek.Tuesday => "T3",
                DayOfWeek.Wednesday => "T4",
                DayOfWeek.Thursday => "T5",
                DayOfWeek.Friday => "T6",
                DayOfWeek.Saturday => "T7",
                DayOfWeek.Sunday => "CN",
                _ => ""
            };

            ws.Cell(2, col++).Value = thu;
        }

        // Style cho 2 hàng header
        var headerRange = ws.Range(1, 1, 2, startCol + daysInMonth + 1);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

        // ===== DỮ LIỆU BẮT ĐẦU TỪ HÀNG 3 =====
        int row = 3;

        var grouped = data.GroupBy(x => x.KhuVuc).OrderBy(g => g.Key);

        foreach (var group in grouped)
        {
            if (!string.IsNullOrEmpty(group.Key))
            {
                ws.Range(row, 1, row, startCol + daysInMonth + 1).Merge();
                ws.Cell(row, 1).Value = $"Khu vực: {group.Key}";
                ws.Range(row, 1, row, startCol + daysInMonth + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#CFE2F3");
                ws.Range(row, 1, row, startCol + daysInMonth + 1).Style.Font.Bold = true;
                row++;
            }

            int stt = 1;
            foreach (var item in group.OrderBy(x => x.MSNV))
            {
                ws.Cell(row, 1).Value = stt++;
                ws.Cell(row, 2).Value = item.MSNV;
                ws.Cell(row, 3).Value = item.HoTen;
                ws.Cell(row, 4).Value = item.ChucVu;
                ws.Cell(row, 5).Value = item.PhongBan;
                ws.Cell(row, 6).Value = item.KhuVuc;

                // fill daily status
                for (int d = 0; d < daysInMonth; d++)
                    ws.Cell(row, startCol + d).Value = item.DailyStatus[d];

                // tổng công
                ws.Cell(row, startCol + daysInMonth).Value = item.TongCong;

                // tổng thời gian (nếu có)
                //ws.Cell(row, startCol + daysInMonth + 1).Value = item. ?? "";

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