using Application.Interfaces.Service;
using Application.Services;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Minio;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

//
// 1️⃣ Load cấu hình trước khi add services
//
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

//
// 2️⃣ Register Services
//

// Minio
builder.Services.AddSingleton<IMinioClient>(_ =>
    new MinioClient()
        .WithEndpoint("localhost", 9000)
        .WithCredentials("admin", "Abcd1234")
        .WithSSL(false)
        .Build()
);

// Controllers + OpenAPI
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Database - DbContext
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
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

// HttpClient insecure (dev only)
var insecureBaseUrl = builder.Configuration["ApiSettings:InsecureBaseUrl"];

builder.Services.AddHttpClient("InsecureClient", client =>
{
    client.BaseAddress = new Uri(insecureBaseUrl!);
    client.Timeout = TimeSpan.FromSeconds(30);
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


//
// 3️⃣ Build app
//
var app = builder.Build();

//
// 4️⃣ Middleware & Endpoints
//

// OpenAPI
app.MapOpenApi();
app.MapScalarApiReference();

// Force HTTP in Dev (avoid SSL issues on localhost)
if (app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        context.Request.Scheme = "http";
        await next();
    });
}

app.UseCors("AllowAll");

// Authorization
app.UseAuthorization();

// Controllers
app.MapControllers();

app.Run();
