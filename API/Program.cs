using Application.Interfaces.Service;
using Application.Services;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Minio;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

#region Minio
builder.Services.AddSingleton<IMinioClient>(_ =>
    new MinioClient()
        .WithEndpoint("localhost", 9000)
        .WithCredentials("admin", "Abcd1234")
        .WithSSL(false)
        .Build()
);
#endregion

// Controllers & OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Repository registrations
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IPositionRepository, PositionRepository>();
builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IAttendanceLogRepository, AttendanceLogRepository>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAttendanceLogService, AttendanceLogService>();
builder.Services.AddScoped<IUploadImageService, UploadImageService>();

// HttpClient insecure
var insecureBaseUrl = builder.Configuration["ApiSettings:InsecureBaseUrl"];

builder.Services.AddHttpClient("InsecureClient", client =>
{
    client.BaseAddress = new Uri(insecureBaseUrl!);
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = (_, _, _, _) => true
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy
            .SetIsOriginAllowed(_ => true)
            .AllowAnyHeader()
            .AllowAnyMethod()
    );
});

# region appsettings
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                     .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
# endregion

var app = builder.Build();

#region Middleware & Endpoints

// Chỉ map OpenAPI 1 lần
app.MapOpenApi();
app.MapScalarApiReference();

// Force HTTP in Dev
if (app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        context.Request.Scheme = "http";
        await next();
    });
}

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();
