using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.Internal;
[Route("api/[controller]")]

public class CheckInController(IHttpClientFactory httpClientFactory) : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;

    [HttpPost("checkin")]
    public async Task<IActionResult> CheckIn(
        [FromForm] IFormFile photo,
        [FromForm] string code,
        [FromForm] double latitude,
        [FromForm] double longitude)
    {
        // === GỌI API NHẬN DIỆN VỚI CLIENT BỎ QUA SSL ===
        var client = _httpClientFactory.CreateClient("InsecureClient"); // ← DÙNG TÊN NÀY

        var formData = new MultipartFormDataContent();
        var imageContent = new StreamContent(photo.OpenReadStream());
        imageContent.Headers.ContentType = new MediaTypeHeaderValue(photo.ContentType);
        formData.Add(imageContent, "file", photo.FileName);
        formData.Add(new StringContent(code), "code");


        HttpResponseMessage response;
        try
        {
            response = await client.PostAsync("recognize", formData); // ← GỌI HTTP
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lỗi gọi API: {ex.Message}");
            return StatusCode(500, new { error = "Không thể kết nối AI", details = ex.Message });
        }

        var jsonResponse = await response.Content.ReadAsStringAsync();
        var longlat = "long: " + longitude + ", Lat: " + latitude;
        
        Console.WriteLine($"AI Response: {jsonResponse}, {longlat}");

        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode, new { error = "AI thất bại", ai_response = jsonResponse });
        }

        return Ok(new
        {
            message = "Chấm công thành công!",
            recognition = System.Text.Json.JsonSerializer.Deserialize<object>(jsonResponse)
        });
    }
}