using API.Middlewares;
using Dms.Application;
using Dms.Application.Interfaces;
using Dms.Domain.Entities;
using Dms.Infrastructure;
using Dms.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký cấu hình từ lớp Application và Infrastructure
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole<int>>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Cấu hình kết hợp Authentication JWT Bearer & Cookie (hỗ trợ cả MVC Views và AJAX)
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? "SuperSecretKeyForDienLanhProject_2026_Minimum_32Bytes!";

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "JWT_OR_COOKIE";
    options.DefaultAuthenticateScheme = "JWT_OR_COOKIE";
    options.DefaultChallengeScheme = "JWT_OR_COOKIE";
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.LoginPath = "/dang-nhap";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
})
.AddPolicyScheme("JWT_OR_COOKIE", "JWT_OR_COOKIE", options =>
{
    options.ForwardDefaultSelector = context =>
    {
        string? authHeader = context.Request.Headers["Authorization"];
        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return JwtBearerDefaults.AuthenticationScheme;
        }
        return CookieAuthenticationDefaults.AuthenticationScheme;
    };
});

// Cấu hình CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Chuẩn hóa routing SEO (URL chữ thường)
builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
});

// Kích hoạt MVC Controllers với Views
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<API.Services.CustomerAccountService>();

var app = builder.Build();

// Đăng ký Middleware xử lý ngoại lệ toàn cục ở đầu pipeline
app.UseMiddleware<ExceptionMiddleware>();

var defaultCulture = new System.Globalization.CultureInfo("vi-VN");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(defaultCulture),
    SupportedCultures = new List<System.Globalization.CultureInfo> { defaultCulture },
    SupportedUICultures = new List<System.Globalization.CultureInfo> { defaultCulture }
});

app.UseHttpsRedirection();

// Cho phép phục vụ static files từ wwwroot (CSS, JS, Images, Fonts)
app.UseStaticFiles();

app.UseRouting();

// Sử dụng CORS policy
app.UseCors("CorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

// 1. Đăng ký route cho Area Admin (Chỉ Role Admin mới được vào các Controller trong Area này)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// 2. Đăng ký MVC default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 3. Map REST API Controllers
app.MapControllers();

// Tự động khởi tạo và seed dữ liệu khi chạy ứng dụng
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
        
        await DbInitializer.SeedDataAsync(context, userManager, roleManager);

        // Chuyển SMTP password từ biến môi trường/User Secrets vào SystemSettings lần đầu.
        var smtpPassword = builder.Configuration["EmailSettings:Password"];
        if (!string.IsNullOrWhiteSpace(smtpPassword))
        {
            var settingService = services.GetRequiredService<ISystemSettingService>();
            var savedPassword = await settingService.GetValueAsync(Dms.Domain.Common.SystemSettingKeys.SmtpPassword);
            if (string.IsNullOrWhiteSpace(savedPassword))
            {
                await settingService.SetValueAsync(
                    Dms.Domain.Common.SystemSettingKeys.SmtpPassword,
                    smtpPassword,
                    "SMTP App Password dùng gửi email thông báo booking");
            }
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Một lỗi đã xảy ra trong quá trình seed dữ liệu.");
    }
}

app.Run();
