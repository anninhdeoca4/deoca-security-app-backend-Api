using API.Extentions;
using Application;
using Application.DTO;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;

[Route("api/[controller]")]
[ApiController]
public class CheckInController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IEmployeeRepository _employeeRepository;
    public CheckInController(IHttpClientFactory httpClientFactory, IEmployeeRepository employeeRepository)
    {
        _httpClientFactory = httpClientFactory;
        _employeeRepository = employeeRepository;
    }

    [HttpPost("checkin")]
    public async Task<IActionResult> CheckIn(CheckInRequest checkInRequest, [FromForm] IFormFile photo)
    {
        if (photo == null || photo.Length == 0)
            return BadRequest("Ảnh không hợp lệ");

        var client = _httpClientFactory.CreateClient("InsecureClient");
        // Từ client điện thoại đẩy qua
        var formData = new MultipartFormDataContent();
        var imageContent = new StreamContent(photo.OpenReadStream());
        imageContent.Headers.ContentType = new MediaTypeHeaderValue(photo.ContentType);
        formData.Add(imageContent, "file", photo.FileName);
        formData.Add(new StringContent(checkInRequest.Code), "code");

        // 0. Tiền xửa lý logic trước khi đẩy các dữ liệu khuôn mặt qua python server vd: check mã nhân viên ...

        var result = _employeeRepository.GetByPropertyAsync(e => e.Code == checkInRequest.Code);
        if (result == null)
        {
            return BaseResponse<string>.BadRequest("Nhân viên này không tồn tại hoặc đã bị xoá").ToActionResult();
        }    

        // Đẩy qua server python
        HttpResponseMessage response;
        try
        {
            response = await client.PostAsync("recognize", formData);
            response.EnsureSuccessStatusCode(); // Ném lỗi nếu không 200
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Lỗi mạng: {ex.Message}");
            return StatusCode(500, new { error = "Không kết nối được AI", details = ex.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lỗi: {ex.Message}");
            return StatusCode(500, new { error = "Lỗi hệ thống", details = ex.Message });
        }

        var jsonResponse = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"AI Response: {jsonResponse}");

        if (string.IsNullOrWhiteSpace(jsonResponse))
            return StatusCode(500, new { error = "AI trả về rỗng" });

        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var faceRecognitionResponse = JsonSerializer.Deserialize<FaceRecognitionResponse>(jsonResponse, options);

            if (faceRecognitionResponse == null)
                return StatusCode(500, new { error = "Parse JSON thất bại", raw = jsonResponse });

            // 1. Xử lý response của khuông mặt trả về ở đây

            // 2. Nếu khuông mặt trả về hợp lệ thì tiến hành lưu các dữ liệu vào bảng chấm công Vd: vị trí, thời gian,...

            // 3. Trả thông báo về lại client điên thoại để xác nhận chấm công thành công - thất bại

            return BaseResponse<FaceRecognitionResponse>
                .SuccessReturn(faceRecognitionResponse)
                .ToActionResult();
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"JSON Error: {ex.Message}");
            return StatusCode(500, new { error = "Lỗi parse JSON", raw = jsonResponse, details = ex.Message });
        }
    }
}