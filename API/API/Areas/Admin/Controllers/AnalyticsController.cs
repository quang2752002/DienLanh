using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace API.Areas.Admin.Controllers
{
    public class AnalyticsController : AdminBaseController
    {
        private readonly IRepairBookingService _bookingService;
        private readonly IRepairService _repairService;

        public AnalyticsController(
            IRepairBookingService bookingService,
            IRepairService repairService)
        {
            _bookingService = bookingService;
            _repairService = repairService;
        }

        // GET: /Admin/Analytics
        public async Task<IActionResult> Index()
        {
            var bookings = await _bookingService.GetAllAsync();
            var repairs = await _repairService.GetAllAsync();
            ViewBag.TotalBookings = bookings.Count();
            ViewBag.Repairs = repairs;
            return View(bookings);
        }
    }
}
