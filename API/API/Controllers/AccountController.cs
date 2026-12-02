using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Dms.Domain.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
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

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ITokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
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
                redirectUrl = !string.IsNullOrEmpty(returnUrl) ? returnUrl : "/Admin"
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
