using Dms.Application.DTOs;
using System.Threading;
using System.Threading.Tasks;

namespace Dms.Application.Interfaces
{
    public interface IBookingEmailSender
    {
        Task SendAsync(RepairBookingDto booking, CancellationToken cancellationToken);
    }
}
