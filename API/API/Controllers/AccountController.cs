using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Dms.Domain.Entities;
using API.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using API.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace API.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly CustomerAccountService _customers;
        private readonly IConfiguration _configuration;
        private readonly IRepairBookingService _bookings;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ITokenService tokenService, CustomerAccountService customers, IConfiguration configuration,
            IRepairBookingService bookings)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _customers = customers;
            _configuration = configuration;
            _bookings = bookings;
        }

        [HttpGet("/dang-nhap")]
        [HttpGet("/Account/Login")]
        public IActionResult Login(string? returnUrl = null)
        {
            if (Request.Path.Value?.StartsWith("/Account/Login", StringComparison.OrdinalIgnoreCase) == true)
            {
                var target = "/dang-nhap";
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    target += $"?returnUrl={Uri.EscapeDataString(returnUrl)}";
                }
                return RedirectPermanent(target);
            }

            ViewBag.ReturnUrl = returnUrl;
            ViewBag.GoogleClientId = _configuration["Authentication:Google:ClientId"];
            return View();
        }

        [HttpPost("/dang-nhap")]
        [HttpPost("/Account/Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request, string? returnUrl = null)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu." });
            }

            var user = await _userManager.FindByNameAsync(request.Username);
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                return Unauthorized(new { message = "Tên đăng nhập hoặc mật khẩu không chính xác." });
            }

            // Sinh JWT Token cho client-side AJAX
            var authResponse = await _tokenService.CreateAuthResponse(user);

            // Đăng nhập Cookie cho MVC session
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim("FullName", user.FullName ?? user.UserName ?? "User")
            };

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
                claims.Add(new Claim("role", role));
            }

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            };

            await _signInManager.SignInAsync(user, isPersistent: true);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return Ok(new
            {
                message = "Đăng nhập thành công!",
                accessToken = authResponse.AccessToken,
                refreshToken = authResponse.RefreshToken,
                user = new
                {
                    id = user.Id,
                    username = user.UserName,
                    fullName = user.FullName,
                    email = user.Email,
                    roles
                },
                redirectUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : (roles.Contains("Admin") ? "/Admin" : "/dat-lich")
            });
        }

        [HttpPost("/dang-nhap/google")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GoogleLogin([FromForm] GoogleLoginRequestDto request, string? returnUrl = null)
        {
            try
            {
                var user = await _customers.GetGoogleCustomerAsync(request.IdToken);
                // Xóa phiên Identity cũ để Google không kế thừa quyền của phiên admin trước đó.
                await _signInManager.SignOutAsync();
                var identity = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.FullName),
                    new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                    new Claim("FullName", user.FullName),
                    new Claim(ClaimTypes.Role, "User"),
                    new Claim("LoginProvider", "Google")
                }, CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity), new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                    });

                var target = Url.IsLocalUrl(returnUrl) ? returnUrl! : "/dat-lich";
                // Không chuyển hướng Google đến trang quản trị kể cả khi truy cập từ đường dẫn login admin.
                if (target.Contains("admin", StringComparison.OrdinalIgnoreCase)) target = "/dat-lich";
                return Ok(new { redirectUrl = target });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        [HttpGet("/lich-su-dich-vu")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> ServiceHistory()
        {
            var customer = await _customers.GetCurrentAsync(User);
            if (customer == null)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return Redirect("/dang-nhap?returnUrl=%2Flich-su-dich-vu");
            }

            var bookings = await _bookings.GetByUserIdAsync(customer.Id);
            return View(new ServiceHistoryViewModel
            {
                Customer = new CustomerAccountViewModel
                {
                    DisplayName = string.IsNullOrWhiteSpace(customer.FullName) ? customer.Email ?? customer.UserName ?? "Khách hàng" : customer.FullName,
                    Email = customer.Email ?? string.Empty,
                    PhoneNumber = customer.PhoneNumber
                },
                Bookings = bookings.ToList()
            });
        }

        [HttpGet("/dang-xuat")]
        [HttpPost("/dang-xuat")]
        [HttpGet("/Account/Logout")]
        [HttpPost("/Account/Logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectPermanent("/");
        }

        [HttpGet("/Account/AccessDenied")]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
