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

    // Cấu hình ca làm việc
    private const double MIN_WORKING_HOURS = 4.0;  // ~7h45' (8h - 15' buffer)
    private const double MAX_WORKING_HOURS = 13.0;   // 13h (12h + 1h buffer)
    [HttpPost("register-employee")]
    public async Task<IActionResult> RegisterEmployee([FromForm] IFormFile facePhoto, [FromForm] RegisterEmployeeDto registerEmployee)
    {
        var lastEmp = await _employeeRepository.GetLastEmployeeByCodeAsync();
        int nextNumber = lastEmp == null
    ? 1
    : int.Parse(lastEmp.Code.Substring(2)) + 1;
        string newCode = $"DC{nextNumber:D3}";
        Employee newEmployee = new Employee
        {
            Code = newCode,
            DepartmentId = registerEmployee.DepartmentId,
            LocationId = registerEmployee.LocationId,
            Name = registerEmployee.Name,
            Phone = registerEmployee.Phone,
            PositionId = registerEmployee.PositionId,
            Email = registerEmployee.Email,
            Status = 1
        };
        try
        {


            // === 4. Gọi AI nhận diện khuôn mặt ===
            HttpClient client = _httpClientFactory.CreateClient("InsecureClient");
            MultipartFormDataContent formData = [];
            StreamContent imageContent = new(facePhoto.OpenReadStream());
            imageContent.Headers.ContentType = new MediaTypeHeaderValue(facePhoto.ContentType);
            formData.Add(imageContent, "file", facePhoto.FileName);
            formData.Add(new StringContent(newCode), "code");
            formData.Add(new StringContent(registerEmployee.Name), "name");


            HttpResponseMessage response;
            try
            {
                response = await client.PostAsync("register", formData);
                _ = response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                // TODO: Log error với ILogger thay vì expose exception
                return BaseResponse<string>.BadRequest($"Python: {ex.Message}").ToActionResult();
            }

            await _employeeRepository.CreateAsync(newEmployee);
        }
        catch (Exception ex)
        {
            return BaseResponse<string>.BadRequest($"Dotnet: {ex.Message}").ToActionResult();
        }
        return BaseResponse<string>.SuccessReturn(newCode).ToActionResult();
    }
    [HttpPost("checkin")]
    public async Task<IActionResult> CheckIn([FromForm] IFormFile photo, [FromForm] string code, [FromForm] double latitude, [FromForm] double longitude)
    {
        // === 1. Validate tọa độ ===
        if (latitude < -90 || latitude > 90 || longitude < -180 || longitude > 180)
        {
            return BaseResponse<string>.BadRequest("Tọa độ không hợp lệ").ToActionResult();
        }

        // === 2. Validate ảnh ===
        if (photo == null || photo.Length == 0)
        {
            return BaseResponse<string>.BadRequest("Ảnh không hợp lệ").ToActionResult();
        }

        // === 3. Kiểm tra nhân viên ===
        Employee? employee = await _employeeRepository.GetByPropertyAsync(e => e.Code == code);
        if (employee == null)
        {
            return BaseResponse<string>.BadRequest("Nhân viên không tồn tại").ToActionResult();
        }

        // === 4. Gọi AI nhận diện khuôn mặt ===
        HttpClient client = _httpClientFactory.CreateClient("InsecureClient");
        MultipartFormDataContent formData = [];
        StreamContent imageContent = new(photo.OpenReadStream());
        imageContent.Headers.ContentType = new MediaTypeHeaderValue(photo.ContentType);
        formData.Add(imageContent, "file", photo.FileName);
        formData.Add(new StringContent(code), "code");

        HttpResponseMessage response;
        try
        {
            response = await client.PostAsync("recognize", formData);
            _ = response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            // TODO: Log error với ILogger thay vì expose exception
            return BaseResponse<string>.BadRequest("Không kết nối được tới server kiểm duyệt khuôn mặt. Vui lòng thử lại.").ToActionResult();
        }

        string jsonResponse = await response.Content.ReadAsStringAsync();
        JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };
        FaceRecognitionResponse? faceRecognitionResponse = JsonSerializer.Deserialize<FaceRecognitionResponse>(jsonResponse, options);

        if (faceRecognitionResponse == null ||
            faceRecognitionResponse.Code != employee.Code ||
            !faceRecognitionResponse.Recognized)
        {
            return BaseResponse<string>.BadRequest($"Khuôn mặt không khớp. Confidence: {faceRecognitionResponse?.Confidence ?? 0:F1}%").ToActionResult();
        }

        // === 5. Lấy bản ghi chưa hoàn tất gần nhất ===
        AttendanceLog? incompleteLog = await _attendanceLogRepository.GetLatestIncompleteLogAsync(employee.Id);

        // === 6. XỬ LÝ LOGIC CHECK-IN / CHECK-OUT ===
        if (incompleteLog == null)
        {
            // === TRƯỜNG HỢP 1: Tạo check-in mới ===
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
                Time = $"{newLog.CheckInTime:HH:mm}"
            };

            return BaseResponse<CheckInResponseDto>
                .SuccessReturn(checkInResponse, $"Check-in thành công lúc {newLog.CheckInTime:HH:mm}")
                .ToActionResult();
        }
        else
        {
            // === TRƯỜNG HỢP 2: Có bản ghi chưa hoàn tất → Xử lý check-out ===

            double hoursSinceCheckIn = (DateTime.Now - incompleteLog.CheckInTime).TotalHours;

            #region Validation thời gian checkout
            // Kiểm tra tối thiểu (cho phép checkout sớm 15 phút)
            if (hoursSinceCheckIn < MIN_WORKING_HOURS)
            {
                return BaseResponse<string>
                    .BadRequest($"Chưa đủ {MIN_WORKING_HOURS} tiếng làm việc. Đã làm: {hoursSinceCheckIn:F1} giờ")
                    .ToActionResult();
            }

            // Kiểm tra tối đa (ngăn quên checkout)
            if (hoursSinceCheckIn > MAX_WORKING_HOURS)
            {
                return BaseResponse<string>
                    .BadRequest($"Ca làm việc không được vượt quá {MAX_WORKING_HOURS} tiếng. " +
                               $"Bạn đã check-in từ {incompleteLog.CheckInTime:dd/MM/yyyy HH:mm} ({hoursSinceCheckIn:F1} giờ trước). " +
                               $"Vui lòng liên hệ quản lý để xử lý.")
                    .ToActionResult();
            }
            #endregion

            // Thực hiện check-out
            incompleteLog.CheckOutTime = DateTime.Now;
            incompleteLog.CheckOutLongitude = longitude;
            incompleteLog.CheckOutLatitude = latitude;

            // Tính số giờ làm việc
            double workingHours = (incompleteLog.CheckOutTime.Value - incompleteLog.CheckInTime).TotalHours;
            incompleteLog.WorkingHours = Math.Round(workingHours, 2);

            // Đánh dấu đủ ngày công nếu >= 8 tiếng
            incompleteLog.IsFullManDay = incompleteLog.WorkingHours >= 8.0;

            await _attendanceLogRepository.UpdateAsync(incompleteLog.Id, incompleteLog);

            CheckInResponseDto checkOutResponse = new()
            {
                Fullname = employee.Name,
                Confidence = faceRecognitionResponse.Confidence,
                Longitude = longitude,
                Latitude = latitude,
                Time = $"{incompleteLog.CheckOutTime:HH:mm}"
            };

            return BaseResponse<CheckInResponseDto>
                .SuccessReturn(checkOutResponse, $"Check-out thành công lúc {incompleteLog.CheckOutTime:HH:mm}. Tổng: {incompleteLog.WorkingHours} giờ")
                .ToActionResult();
        }
    }
}