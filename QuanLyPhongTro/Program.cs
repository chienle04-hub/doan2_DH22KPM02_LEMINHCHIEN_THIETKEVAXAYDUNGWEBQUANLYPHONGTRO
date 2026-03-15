using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Middlewares;
using QuanLyPhongTro.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình Authentication & Database
var jwtKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY") ?? builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwtKey))
{
    throw new InvalidOperationException("JWT_SECRET_KEY is missing.");
}

var jwtSettings = builder.Configuration.GetSection("Jwt");
if (!jwtSettings.Exists())
{
    throw new InvalidOperationException("Jwt section is missing in appsettings.json.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✅ Cấu hình MVC để hỗ trợ Razor Views
// Cấu hình CORS an toàn hơn
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() 
    ?? new[] { "http://localhost:3000", "https://localhost:3000" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins",
        builder =>
        {
            builder.WithOrigins(allowedOrigins)
                   .AllowAnyMethod()
                   .AllowAnyHeader()
                   .AllowCredentials()
                   .WithExposedHeaders("Content-Disposition");
        });
});

// Cấu hình Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Thêm Health Checks
builder.Services.AddHealthChecks();

// Cấu hình Controllers với JSON options
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // Giữ nguyên tên thuộc tính
        options.JsonSerializerOptions.WriteIndented = true; // Định dạng JSON đẹp hơn
    });

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<PhongService>(); // Đăng ký dịch vụ PhongService
builder.Services.AddScoped<AnhService>();
builder.Services.AddScoped<DichVuService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<ThanhToanService>();
builder.Services.AddScoped<IThongBaoService, ThongBaoService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddHostedService<NhacNhoThanhToanService>(); // Nhắc nhở phiếu chưa thanh toán mỗi ngày lúc 8:00

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Thêm Security Headers
app.UseMiddleware<SecurityHeadersMiddleware>();

// ✅ Cho phép truy cập file tĩnh từ wwwroot
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Sử dụng CORS với policy đã cấu hình
app.UseCors("AllowSpecificOrigins");

// Sử dụng Global Exception Handler
app.UseMiddleware<GlobalExceptionHandler>();

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Thêm endpoint cho health check
app.MapHealthChecks("/health");

// ✅ Cấu hình định tuyến để hiển thị Razor View
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ✅ Điều hướng mặc định đến trang đăng ký
app.MapFallbackToController("{*path:regex(^(?!api($|/)).*)}", "Index", "Home");

app.Run();