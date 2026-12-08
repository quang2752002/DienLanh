using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Dms.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace API.Services
{
    public sealed class CustomerAccountService
    {
        private readonly UserManager<ApplicationUser> _users;
        private readonly IGoogleAuthService _google;
        private readonly ILogger<CustomerAccountService> _logger;

        public CustomerAccountService(UserManager<ApplicationUser> users, IGoogleAuthService google, ILogger<CustomerAccountService> logger)
        {
            _users = users;
            _google = google;
            _logger = logger;
        }

        public async Task<ApplicationUser> GetGoogleCustomerAsync(string idToken)
        {
            var profile = await _google.VerifyGoogleTokenAsync(idToken)
                ?? throw new UnauthorizedAccessException("Không thể xác thực tài khoản Google.");
            var user = await _users.FindByLoginAsync("Google", profile.Subject);
            if (user == null)
            {
                // Không tự liên kết bằng email với tài khoản mật khẩu/quản trị đã có.
                if (await _users.FindByEmailAsync(profile.Email) != null)
                    throw new UnauthorizedAccessException("Email này đã có tài khoản. Vui lòng dùng cách đăng nhập đã đăng ký.");

                user = new ApplicationUser
                {
                    UserName = profile.Email,
                    Email = profile.Email,
                    EmailConfirmed = true,
                    FullName = profile.Name
                };
                var created = await _users.CreateAsync(user);
                if (!created.Succeeded) throw new UnauthorizedAccessException("Không thể tạo tài khoản Google.");
                var linked = await _users.AddLoginAsync(user, new UserLoginInfo("Google", profile.Subject, "Google"));
                if (!linked.Succeeded)
                {
                    await _users.DeleteAsync(user);
                    throw new UnauthorizedAccessException("Không thể liên kết tài khoản Google.");
                }
            }

            if (await _users.IsInRoleAsync(user, "Admin") ||
                (await _users.GetClaimsAsync(user)).Any(c => (c.Type == ClaimTypes.Role || c.Type == "role") && c.Value == "Admin") ||
                await _users.IsLockedOutAsync(user))
                throw new UnauthorizedAccessException("Đăng nhập Google chỉ dành cho khách hàng.");

            return user;
        }

        public async Task<ApplicationUser?> GetCurrentAsync(ClaimsPrincipal principal) => await _users.GetUserAsync(principal);

        public async Task SaveBookingProfileAsync(ClaimsPrincipal principal, RepairBookingDto booking)
        {
            if (principal.Identity?.IsAuthenticated != true || principal.IsInRole("Admin")) return;
            try
            {
                var user = await _users.GetUserAsync(principal);
                if (user == null || user.Id != booking.UserId) return;
                user.FullName = booking.CustomerName.Trim();
                var phone = booking.PhoneNumber.Trim();
                if (user.PhoneNumber != phone)
                {
                    user.PhoneNumber = phone;
                    user.PhoneNumberConfirmed = false;
                }
                var result = await _users.UpdateAsync(user);
                if (!result.Succeeded) _logger.LogWarning("Không thể lưu thông tin đặt lịch cho tài khoản {UserId}.", user.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không thể cập nhật hồ sơ sau khi lưu booking {BookingId}.", booking.Id);
            }
        }
    }
}
