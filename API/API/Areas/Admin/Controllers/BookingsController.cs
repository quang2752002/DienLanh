using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Areas.Admin.Controllers
{
    public class BookingsController : AdminBaseController
    {
        private readonly IRepairBookingService _bookingService;
        private readonly IRepairService _repairService;

        public BookingsController(
            IRepairBookingService bookingService,
            IRepairService repairService)
        {
            _bookingService = bookingService;
            _repairService = repairService;
        }

        // GET: /Admin/Bookings
        public async Task<IActionResult> Index()
        {
            var bookings = await _bookingService.GetAllAsync();
            var repairs = await _repairService.GetAllAsync();
            ViewBag.Repairs = repairs;
            return View(bookings);
        }
    }
}
