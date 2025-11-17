using System.Net.Http.Headers;
using System.Text.Json;
using API.Extentions;
using Application;
using Application.DTO;
using Infrastructure.Entities;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class CheckInController(IHttpClientFactory httpClientFactory, IEmployeeRepository employeeRepository, IAttendanceLogRepository attendanceLogRepository) : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly IEmployeeRepository _employeeRepository = employeeRepository;
    private readonly IAttendanceLogRepository _attendanceLogRepository = attendanceLogRepository;

    [HttpPost("checkin")]
    public async Task<IActionResult> CheckIn([FromForm] IFormFile photo, [FromForm] string code, [FromForm] double latitude, [FromForm] double longitude)
    {
        // === 1. Validate ảnh ===
        if (photo == null || photo.Length == 0)
        {
            return BaseResponse<string>.BadRequest("Ảnh không hợp lệ").ToActionResult();
        }

        HttpClient client = _httpClientFactory.CreateClient("InsecureClient");
        MultipartFormDataContent formData = [];
        StreamContent imageContent = new(photo.OpenReadStream());
        imageContent.Headers.ContentType = new MediaTypeHeaderValue(photo.ContentType);
        formData.Add(imageContent, "file", photo.FileName);
        formData.Add(new StringContent(code), "code");

        // === 2. Kiểm tra nhân viên ===
        Employee? employee = await _employeeRepository.GetByPropertyAsync(e => e.Code == code);
        if (employee == null)
        {
            return BaseResponse<string>.BadRequest("Nhân viên không tồn tại").ToActionResult();
        }

        // === 3. Gọi AI nhận diện khuôn mặt ===
        HttpResponseMessage response;
        try
        {
            response = await client.PostAsync("recognize", formData);
            _ = response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Không kết nối được AI", details = ex.Message });
        }

        string jsonResponse = await response.Content.ReadAsStringAsync();
        JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };
        FaceRecognitionResponse? faceRecognitionResponse = JsonSerializer.Deserialize<FaceRecognitionResponse>(jsonResponse, options);

        if (faceRecognitionResponse == null ||
            faceRecognitionResponse.Code != employee.Code ||
            !faceRecognitionResponse.Recognized)
        {
            return BaseResponse<string>.BadRequest("Khuôn mặt không khớp" + ", " + "Confidence: " + faceRecognitionResponse.Recognized).ToActionResult();
        }

        DateTime today = DateTime.Today;

        // === 4. Lấy bản ghi chấm công hôm nay ===
        AttendanceLog todayLog = await _attendanceLogRepository.GetTodayLogAsync(employee.Id, today);

        // === 5. XỬ LÝ LOGIC CHECK-IN / CHECK-OUT ===
        if (todayLog == null)
        {
            // Chưa check-in → Tạo mới
            AttendanceLog newLog = new()
            {
                EmployeeId = employee.Id,
                CheckInTime = DateTime.Now,
                CheckInLongitude = longitude,
                CheckInLatitude = latitude
            };

            await _attendanceLogRepository.CreateAsync(newLog);


            CheckInResponseDto checkInResponse = new()
            {
                Fullname = employee.Name,
                Confidence = faceRecognitionResponse.Confidence,
                Latitude = latitude,
                Longitude = longitude,
                Time = $"{newLog.CheckInTime:HH: mm}"
            };

            return BaseResponse<CheckInResponseDto>
                .SuccessReturn(checkInResponse, $"Check-in thành công lúc {newLog.CheckInTime:HH:mm}")
                .ToActionResult();
        }
        else if (todayLog.CheckInTime != null && todayLog.CheckOutTime == null)
        {
            // Đã check-in, chưa check-out → Kiểm tra đủ 3 tiếng chưa
            int hoursSinceCheckIn = (DateTime.Now - todayLog.CheckInTime).Minutes;

            #region Thời gian có thể check-out
            // mẫu thôi 1' là có thể check-out
            if (hoursSinceCheckIn < 2)
            {
                return BaseResponse<string>
                    .BadRequest($"Chưa đủ 3 tiếng làm việc. Đã làm: {hoursSinceCheckIn:F1} giờ")
                    .ToActionResult();
            }
            #endregion
            // Đủ 3 tiếng → Cho check-out
            todayLog.CheckOutTime = DateTime.Now;
            todayLog.CheckOutLongitude = longitude;
            todayLog.CheckOutLatitude = latitude;

            // 🕒 Tính số giờ làm việc
            double workingHours = (todayLog.CheckOutTime.Value - todayLog.CheckInTime).TotalHours;
            todayLog.WorkingHours = Math.Round(workingHours, 2);

            // ✅ Đánh dấu đủ ngày công nếu >= 8 tiếng
            todayLog.IsFullManDay = todayLog.WorkingHours >= 8.0;

            await _attendanceLogRepository.UpdateAsync(todayLog.Id, todayLog);

            CheckInResponseDto checkOutResponse = new()
            {
                Fullname = employee.Name,
                Confidence = faceRecognitionResponse.Confidence,
                Longitude = longitude,
                Latitude = latitude,
                Time = $"{todayLog.CheckOutTime:HH: mm}"
            };

            return BaseResponse<CheckInResponseDto>
                .SuccessReturn(checkOutResponse, $"Check-out thành công lúc {todayLog.CheckOutTime:HH:mm}")
                .ToActionResult();
        }
        else
        {
            // Đã check-out rồi
            return BaseResponse<string>
                .BadRequest("Bạn đã hoàn tất chấm công hôm nay")
                .ToActionResult();
        }
    }
}