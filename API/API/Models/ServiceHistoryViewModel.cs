using Dms.Application.DTOs;

namespace API.Models
{
    public sealed class ServiceHistoryViewModel
    {
        public CustomerAccountViewModel Customer { get; set; } = new();
        public IReadOnlyList<RepairBookingDto> Bookings { get; set; } = Array.Empty<RepairBookingDto>();
    }
}
