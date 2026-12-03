using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Dms.Domain.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;

namespace Dms.Infrastructure.Services
{
    public sealed class BookingEmailSender : IBookingEmailSender
    {
        private readonly ISystemSettingService _settings;
        private readonly IConfiguration _configuration;
        private readonly ILogger<BookingEmailSender> _logger;

        public BookingEmailSender(
            ISystemSettingService settings,
            IConfiguration configuration,
            ILogger<BookingEmailSender> logger)
        {
            _settings = settings;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendAsync(RepairBookingDto booking, CancellationToken cancellationToken)
        {
            var recipient = await _settings.GetValueAsync(SystemSettingKeys.Email);
            if (string.IsNullOrWhiteSpace(recipient))
            {
                _logger.LogWarning("Bỏ qua email booking {BookingId}: chưa cấu hình SystemSettingKeys.Email.", booking.Id);
                return;
            }

            var smtp = _configuration.GetSection("EmailSettings");
            var host = smtp["Host"];
            var from = smtp["From"];
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
            {
                _logger.LogWarning("Bỏ qua email booking {BookingId}: thiếu cấu hình EmailSettings:Host hoặc EmailSettings:From.", booking.Id);
                return;
            }

            var body = string.Join(Environment.NewLine, new[]
            {
                "Khách hàng vừa đặt dịch vụ.",
                string.Empty,
                $"Mã đặt dịch vụ: {booking.Id}",
                $"Dịch vụ: {booking.RepairName ?? $"Dịch vụ #{booking.RepairId}"}",
                $"Khách hàng: {booking.CustomerName}",
                $"Điện thoại: {booking.PhoneNumber}",
                $"Thời gian: {booking.BookingDate:dd/MM/yyyy HH:mm}",
                $"Ghi chú: {booking.Notes ?? "Không có"}"
            });

            using var message = new MailMessage(from, recipient, $"Đăng ký dịch vụ mới #{booking.Id}", body);
            using var client = new SmtpClient(host, int.TryParse(smtp["Port"], out var port) ? port : 587)
            {
                EnableSsl = bool.TryParse(smtp["EnableSsl"], out var enableSsl) ? enableSsl : true,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            var username = smtp["Username"];
            var password = smtp["Password"];
            if (!string.IsNullOrWhiteSpace(username))
                client.Credentials = new System.Net.NetworkCredential(username, password ?? string.Empty);

            cancellationToken.ThrowIfCancellationRequested();
            await client.SendMailAsync(message);
            _logger.LogInformation("Đã gửi email booking {BookingId} đến {Recipient}.", booking.Id, recipient);
        }
    }
}
