using Application.Interfaces.Service;
using Microsoft.AspNetCore.Http;
using Minio;
using Minio.DataModel.Args;

namespace Application.Services
{
    public class UploadImageService(IMinioClient minioClient) : IUploadImageService
    {
        public async Task<BaseResponse<string>> UploadImageAsync(IFormFile image, string folder = "default")
        {
            // 1. Validate file
            if (image == null || image.Length == 0)
                return BaseResponse<string>.BadRequest("Không có file hoặc file rỗng");

            // 2. Kiểm tra định dạng ảnh
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".pdf" };
            var extension = Path.GetExtension(image.FileName)?.ToLowerInvariant() ?? "";
            if (!allowedExtensions.Contains(extension))
                return BaseResponse<string>.BadRequest("Chỉ chấp nhận file ảnh hoặc PDF");

            // 3. Tạo tên file duy nhất
            var fileName = $"{Guid.NewGuid()}{extension}";
            var objectName = string.IsNullOrEmpty(folder) ? fileName : $"{folder.TrimEnd('/')}/{fileName}";

            try
            {
                // 4. Kiểm tra & tạo bucket nếu chưa tồn tại
                var bucketName = folder;
                var beArgs = new BucketExistsArgs().WithBucket(bucketName);
                bool found = await minioClient.BucketExistsAsync(beArgs);
                if (!found)
                {
                    await minioClient.MakeBucketAsync(new MakeBucketArgs().WithBucket(bucketName));
                }

                // 5. Upload file
                var args = new PutObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(objectName)
                    .WithStreamData(image.OpenReadStream())
                    .WithObjectSize(image.Length)
                    .WithContentType(image.ContentType ?? "application/octet-stream");

                await minioClient.PutObjectAsync(args);

                // 6. Tạo Presigned URL (có hiệu lực 7 ngày)
                var urlArgs = new PresignedGetObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(objectName)
                    .WithExpiry(60 * 60 * 24 * 7); // 7 ngày

                string url = await minioClient.PresignedGetObjectAsync(urlArgs);

                return BaseResponse<string>.SuccessReturn(url); // Trả về URL để frontend dùng
            }
            catch (Exception ex)
            {
                // Log lỗi ở đây nếu có ILogger
                return BaseResponse<string>.InternalServerError($"Tải lên thất bại \n Lỗi: {ex.Message}"); // Trả về URL để frontend dùng
            }
        }
    }
}