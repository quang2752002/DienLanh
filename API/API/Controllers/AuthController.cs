using Dms.Application.DTOs;
using API.Services;
using Dms.Application.Interfaces;
using Dms.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IGoogleAuthService _googleAuthService;
        private readonly IRecaptchaService _recaptchaService;
        private readonly CustomerAccountService _customers;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            ITokenService tokenService,
            IGoogleAuthService googleAuthService,
            IRecaptchaService recaptchaService, CustomerAccountService customers)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _googleAuthService = googleAuthService;
            _recaptchaService = recaptchaService;
            _customers = customers;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            // Tạm thời tắt kiểm tra Recaptcha
            /*
            if (string.IsNullOrEmpty(request.RecaptchaToken))
            {
                return BadRequest("Recaptcha token is required.");
            }

            var isRecaptchaValid = await _recaptchaService.VerifyTokenAsync(request.RecaptchaToken);
            if (!isRecaptchaValid)
            {
                return BadRequest("Invalid Recaptcha.");
            }
            */

            var user = await _userManager.FindByNameAsync(request.Username);
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                return Unauthorized("Invalid username or password.");
            }

            var authResponse = await _tokenService.CreateAuthResponse(user);
            return Ok(authResponse);
        }

        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequestDto request)
        {
            try
            {
                var user = await _customers.GetGoogleCustomerAsync(request.IdToken);
                var authResponse = await _tokenService.CreateAuthResponse(user);
                return Ok(authResponse);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
        {
            try
            {
                var response = await _tokenService.RefreshAsync(request.AccessToken, request.RefreshToken);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
        }
    }
}
