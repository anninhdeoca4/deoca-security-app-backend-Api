using API.Extentions;
using Application;
using Application.DTO;
using Application.Interfaces.Service;
using ClosedXML.Excel;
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
    [HttpGet("export-detail/{year:int}/{month:int}/detail/{msnv}")]
    public async Task<IActionResult> ExportEmployeeDetailExcel(int year, int month, string msnv)
    {
        var detail = await attendanceLogService.GetEmployeeMonthlyDetailAsync(msnv, year, month);

        if (detail == null)
            return NotFound("Không tìm thấy nhân viên hoặc dữ liệu chấm công.");

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add($"ChiTiet_{detail.MSHT}");

        int row = 1;

        // ===== HEADER CÔNG TY =====
        ws.Range(row, 1, row, 5).Merge();
        ws.Cell(row, 1).Value = "CÔNG TY CỔ PHẦN AN NINH ĐÈO CẢ";
        ws.Cell(row, 1).Style.Font.Bold = true;
        ws.Cell(row, 1).Style.Font.FontSize = 14;
        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        row++;

        ws.Range(row, 1, row, 5).Merge();
        ws.Cell(row, 1).Value = "32 Thạch Thị Thanh - Phường Tân Định - TP HCM";
        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(row, 1).Style.Font.FontSize = 11;
        row += 2;

        // ===== TIÊU ĐỀ CHÍNH =====
        ws.Range(row, 1, row, 5).Merge();
        ws.Cell(row, 1).Value = "CHI TIẾT CHẤM CÔNG";
        ws.Cell(row, 1).Style.Font.Bold = true;
        ws.Cell(row, 1).Style.Font.FontSize = 13;
        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        row++;

        ws.Range(row, 1, row, 5).Merge();
        ws.Cell(row, 1).Value = $"Tháng {month}/{year}";
        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        row += 2;

        // ===== THÔNG TIN NHÂN VIÊN =====

        // Hàng MSHT
        ws.Cell(row, 1).Value = "MSHT:";
        ws.Cell(row, 2).Value = detail.MSHT;
        row++;

        // Hàng họ tên
        ws.Cell(row, 1).Value = "Họ tên:";
        ws.Cell(row, 2).Value = detail.FullName;
        row++;

        // Hàng vị trí
        ws.Cell(row, 1).Value = "Vị trí:";
        ws.Cell(row, 2).Value = detail.Position;
        row++;

        // Hàng phòng ban
        ws.Cell(row, 1).Value = "Phòng ban:";
        ws.Cell(row, 2).Value = detail.Department;
        row++;

        // ===== HEADER BẢNG =====
        ws.Cell(row, 1).Value = "Ngày";
        ws.Cell(row, 2).Value = "Chấm công vào";
        ws.Cell(row, 3).Value = "Chấm công ra";
        ws.Cell(row, 4).Value = "Giờ làm";
        ws.Cell(row, 5).Value = "Ghi chú";

        var header = ws.Range(row, 1, row, 5);
        header.Style.Font.Bold = true;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#D9D9D9");
        header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        header.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        header.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        row++;

        // ===== DATA =====
        foreach (var d in detail.Days)
        {
            ws.Cell(row, 1).Value = d.Day;
            ws.Cell(row, 2).Value = d.CheckIn;
            ws.Cell(row, 3).Value = d.CheckOut;
            ws.Cell(row, 4).Value = d.Hours;
            ws.Cell(row, 5).Value = d.Note;

            ws.Range(row, 1, row, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(row, 1, row, 5).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            row++;
        }

        // ===== FORMAT =====
        ws.Columns().AdjustToContents();
        ws.Column(5).Width = 40; // cột ghi chú rộng hơn

        // ===== TRẢ FILE =====
        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        stream.Position = 0;

        return File(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"ChiTietChamCong_{detail.MSHT}_{month:00}_{year}.xlsx"
        );
    }


    [HttpGet("export-full")]
    public async Task<IActionResult> ExportFullAttendance(int month, int year, bool isSimplify)
    {
        var data = await attendanceLogService.GetAllEmployeeMonthlyDetailForExcelAsync(month, year, isSimplify);
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add($"Chấm công tháng {month} năm {year}");

        int daysInMonth = DateTime.DaysInMonth(year, month);

        // ===== TIÊU ĐỀ CHÍNH =====
        ws.Range(1, 1, 1, 9 + daysInMonth + 6).Merge();
        ws.Cell(1, 1).Value = "CÔNG TY CỔ PHẦN AN NINH ĐÈO CẢ";
        ws.Cell(1, 1).Style.Font.Bold = true;
        //ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Range(2, 1, 2, 9 + daysInMonth + 6).Merge();
        ws.Cell(2, 1).Value = "32 Thạch Thị Thanh - Phường Tân Định - TP HCM";
        //ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Range(3, 1, 3, 9 + daysInMonth + 6).Merge();
        ws.Cell(3, 1).Value = "BẢNG CHẤM CÔNG";
        ws.Cell(3, 1).Style.Font.Bold = true;
        ws.Cell(3, 1).Style.Font.FontSize = 14;
        ws.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Range(4, 1, 4, 9 + daysInMonth + 6).Merge();
        ws.Cell(4, 1).Value = $"Tháng {month} năm {year}";
        ws.Cell(4, 1).Style.Font.Bold = true;
        ws.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // ===== HEADER =====
        int headerRow = 5;

        ws.Cell(headerRow, 1).Value = "TT";
        ws.Cell(headerRow, 2).Value = "MS HT";
        ws.Cell(headerRow, 3).Value = "MS NV";
        ws.Cell(headerRow, 4).Value = "HỌ TÊN";
        ws.Cell(headerRow, 5).Value = "CHỨC VỤ";
        ws.Cell(headerRow, 6).Value = "PHÒNG BAN";
        ws.Cell(headerRow, 7).Value = "KV";
        ws.Cell(headerRow, 8).Value = "Ngày\n nhận việc".ToUpper();
        ws.Cell(headerRow, 8).Style.Alignment.WrapText = true;

        ws.Cell(headerRow, 9).Value = "Ngày nghỉ\n việc, Đ/c".ToUpper();
        ws.Cell(headerRow, 9).Style.Alignment.WrapText = true;


        // Ngày số
        int dayStartCol = 10;
        for (int d = 1; d <= daysInMonth; d++)
            ws.Cell(headerRow, dayStartCol + d - 1).Value = d.ToString("00");

        // Cột tổng hợp
        int sumStartCol = dayStartCol + daysInMonth;

        ws.Cell(headerRow, sumStartCol).Value = "Ngày\n Công\nChuẩn";
        ws.Cell(headerRow, sumStartCol).Style.Alignment.WrapText = true;

        ws.Cell(headerRow, sumStartCol + 1).Value = "Ngày làm\nthực tế";
        ws.Cell(headerRow, sumStartCol + 1).Style.Alignment.WrapText = true;

        ws.Cell(headerRow, sumStartCol + 2).Value = "Tổng\n ngày F";
        ws.Cell(headerRow, sumStartCol + 2).Style.Alignment.WrapText = true;

        ws.Cell(headerRow, sumStartCol + 3).Value = "Tổng\n L,Rc";
        ws.Cell(headerRow, sumStartCol + 3).Style.Alignment.WrapText = true;

        ws.Cell(headerRow, sumStartCol + 4).Value = "Tổng\n O,TS";
        ws.Cell(headerRow, sumStartCol + 4).Style.Alignment.WrapText = true;

        ws.Cell(headerRow, sumStartCol + 5).Value = "Tổng\n K,Vo";
        ws.Cell(headerRow, sumStartCol + 5).Style.Alignment.WrapText = true;

        ws.Cell(headerRow, sumStartCol + 6).Value = "Tổng\n ngày công\ntính lương";
        ws.Cell(headerRow, sumStartCol + 6).Style.Alignment.WrapText = true;


        // Dòng 6: thứ
        for (int d = 1; d <= daysInMonth; d++)
        {
            var date = new DateTime(year, month, d);
            string thu = date.DayOfWeek switch
            {
                DayOfWeek.Monday => "T.Hai",
                DayOfWeek.Tuesday => "T.Ba",
                DayOfWeek.Wednesday => "T.Tư",
                DayOfWeek.Thursday => "T.Năm",
                DayOfWeek.Friday => "T.Sáu",
                DayOfWeek.Saturday => "T.Bảy",
                DayOfWeek.Sunday => "C.Nhật",
                _ => ""
            };

            var cell = ws.Cell(headerRow + 1, dayStartCol + d - 1);
            cell.Value = thu;
            cell.Style.Alignment.TextRotation = 90;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }

        // Merge ngày (3 hàng)
        for (int d = 1; d <= daysInMonth; d++)
        {
            ws.Range(headerRow + 1, dayStartCol + d - 1,
                     headerRow + 2, dayStartCol + d - 1).Merge();
        }

        // Merge phần cố định
        for (int col = 1; col <= 9; col++)
            ws.Range(headerRow, col, headerRow + 2, col).Merge();

        // Merge cột tổng hợp (7 cột)
        for (int i = 0; i <= 6; i++)
            ws.Range(headerRow, sumStartCol + i, headerRow + 2, sumStartCol + i).Merge();

        // Style header
        var headerRange = ws.Range(headerRow, 1, headerRow + 2, sumStartCol + 6);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
        headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        // ===== CHÚ THÍCH BÊN PHẢI =====
        //int noteCol = sumStartCol + 7;
        //ws.Cell(headerRow, noteCol).Value = "Chú ý:";
        //ws.Cell(headerRow, noteCol).Style.Font.Bold = true;

        //ws.Cell(headerRow + 1, noteCol).Value = "Chấm 1 công";
        //ws.Cell(headerRow + 1, noteCol + 1).Value = "- 1";
        //ws.Cell(headerRow + 1, noteCol + 2).Value = "Nghỉ lễ, tết";
        //ws.Cell(headerRow + 1, noteCol + 3).Value = "- L";

        //ws.Cell(headerRow + 2, noteCol).Value = "Chấm nửa công";
        //ws.Cell(headerRow + 2, noteCol + 1).Value = "- P/2";
        //ws.Cell(headerRow + 2, noteCol + 2).Value = "Nghỉ việc riêng (không lương)";
        //ws.Cell(headerRow + 2, noteCol + 3).Value = "- Ro";

        // ===== DATA =====
        int row = headerRow + 3;
        int stt = 1;

        foreach (var item in data.OrderBy(x => x.MSNV))
        {
            ws.Cell(row, 1).Value = stt++;
            ws.Cell(row, 2).Value = item.MSHT;
            ws.Cell(row, 3).Value = item.MSNV;
            ws.Cell(row, 4).Value = item.HoTen;
            ws.Cell(row, 5).Value = item.ChucVu;
            ws.Cell(row, 6).Value = item.PhongBan;
            ws.Cell(row, 7).Value = item.KhuVuc;
            ws.Cell(row, 8).Value = item.NgayVaoCongTy;
            ws.Cell(row, 9).Value = ""; // Ngày nghỉ việc, Đ/c

            for (int d = 0; d < daysInMonth; d++)
            {
                var val = item.DailyStatus[d];
                var cell = ws.Cell(row, dayStartCol + d);
                cell.Value = val;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Color
                if (val == "P/2" || val == "F/2")
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFFF00");
                else if (val == "P")
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFC7CE");
                else if (val == "F")
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#C6EFCE");
                else if (val == "TS")
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFEB9C");
            }

            // Tổng hợp
            ws.Cell(row, sumStartCol).Value = "23.0"; // Ngay Cong Chuan
            ws.Cell(row, sumStartCol + 1).Value = item.TongCong; // item.NgayLamThucTe;
            ws.Cell(row, sumStartCol + 2).Value = "";
            ws.Cell(row, sumStartCol + 3).Value = "";
            ws.Cell(row, sumStartCol + 4).Value = "";
            ws.Cell(row, sumStartCol + 5).Value = "";
            ws.Cell(row, sumStartCol + 6).Value = item.TongCong;

            // Border row
            ws.Range(row, 1, row, sumStartCol + 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(row, 1, row, sumStartCol + 6).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            row++;
        }

        // ===== CHÚ THÍCH DƯỚI =====
        //row += 2;
        //ws.Cell(row, noteCol).Value = "Nghỉ phép";
        //ws.Cell(row, noteCol + 1).Value = "- F";
        //ws.Cell(row, noteCol + 2).Value = "Nghỉ không phép";
        //ws.Cell(row, noteCol + 3).Value = "- Vo";

        //row++;
        //ws.Cell(row, noteCol).Value = "Nghỉ thai sản";
        //ws.Cell(row, noteCol + 1).Value = "- TS";
        //ws.Cell(row, noteCol + 2).Value = "Nghỉ phép có lương";
        //ws.Cell(row, noteCol + 3).Value = "- F/2";

        //row++;
        //ws.Cell(row, noteCol).Value = "Nghỉ ốm";
        //ws.Cell(row, noteCol + 1).Value = "- O";

        // ===== ADJUST COLUMNS =====
        ws.Column(1).Width = 5;
        ws.Column(2).Width = 8;
        ws.Column(3).Width = 10;
        ws.Column(4).Width = 20;
        ws.Column(5).Width = 18;
        ws.Column(6).Width = 15;
        ws.Column(7).Width = 6;
        ws.Column(8).Width = 12;
        ws.Column(9).Width = 15;

        for (int d = 0; d < daysInMonth; d++)
            ws.Column(dayStartCol + d).Width = 4;

        for (int i = 0; i <= 6; i++)
            ws.Column(sumStartCol + i).Width = 12;

        ws.Row(headerRow).Height = 20;
        ws.Row(headerRow + 1).Height = 20;
        ws.Row(headerRow + 2).Height = 20;

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"ChamCong_{month:00}_{year}.xlsx");
    }
}