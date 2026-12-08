using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Dms.Domain.Common;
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
        private readonly ILogger<BookingEmailSender> _logger;

        public BookingEmailSender(
            ISystemSettingService settings,
            ILogger<BookingEmailSender> logger)
        {
            _settings = settings;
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

            var host = await _settings.GetValueAsync(SystemSettingKeys.SmtpHost);
            var from = await _settings.GetValueAsync(SystemSettingKeys.SmtpFrom);
            var username = await _settings.GetValueAsync(SystemSettingKeys.SmtpUsername);
            var password = await _settings.GetValueAsync(SystemSettingKeys.SmtpPassword);
            var portValue = await _settings.GetValueAsync(SystemSettingKeys.SmtpPort, "587");
            var enableSslValue = await _settings.GetValueAsync(SystemSettingKeys.SmtpEnableSsl, "true");

            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from) ||
                string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                _logger.LogWarning("Bỏ qua email booking {BookingId}: chưa cấu hình đầy đủ SMTP trong SystemSettings.", booking.Id);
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
            using var client = new SmtpClient(host, int.TryParse(portValue, out var port) ? port : 587)
            {
                EnableSsl = bool.TryParse(enableSslValue, out var enableSsl) ? enableSsl : true,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            client.Credentials = new System.Net.NetworkCredential(username, password);

            cancellationToken.ThrowIfCancellationRequested();
            await client.SendMailAsync(message);
            _logger.LogInformation("Đã gửi email booking {BookingId} đến {Recipient}.", booking.Id, recipient);
        }
    }
}
