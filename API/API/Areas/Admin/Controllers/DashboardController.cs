using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace API.Areas.Admin.Controllers
{
    public class DashboardController : AdminBaseController
    {
        private readonly IRepairBookingService _bookingService;
        private readonly IRepairService _repairService;
        private readonly ICategoryService _categoryService;

        public DashboardController(
            IRepairBookingService bookingService,
            IRepairService repairService,
            ICategoryService categoryService)
        {
            _bookingService = bookingService;
            _repairService = repairService;
            _categoryService = categoryService;
        }

        // GET: /Admin or /Admin/Dashboard
        [HttpGet("/Admin")]
        [HttpGet("/Admin/Dashboard")]
        [HttpGet("/Admin/Dashboard/Index")]
        public async Task<IActionResult> Index()
        {
            var bookings = await _bookingService.GetAllAsync();
            var repairs = await _repairService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();

            ViewBag.TotalBookings = bookings.Count();
            ViewBag.PendingBookings = bookings.Count(b => b.Status == "Pending");
            ViewBag.ConfirmedBookings = bookings.Count(b => b.Status == "Confirmed");
            ViewBag.CompletedBookings = bookings.Count(b => b.Status == "Completed");
            ViewBag.CancelledBookings = bookings.Count(b => b.Status == "Cancelled");
            ViewBag.TotalRepairs = repairs.Count();
            ViewBag.TotalCategories = categories.Count();

            // Lấy 8 lịch hẹn mới nhất
            ViewBag.RecentBookings = bookings.Take(8).ToList();

            return View();
        }
    }
}
