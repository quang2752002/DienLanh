using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace API.Controllers
{
    public class BookingController : Controller
    {
        private readonly IRepairBookingService _bookingService;
        private readonly IRepairService _repairService;
        private readonly ICategoryService _categoryService;

        public BookingController(
            IRepairBookingService bookingService,
            IRepairService repairService,
            ICategoryService categoryService)
        {
            _bookingService = bookingService;
            _repairService = repairService;
            _categoryService = categoryService;
        }

        // GET: /Booking or /dat-lich
        [HttpGet]
        [Route("Booking")]
        [Route("dat-lich")]
        public async Task<IActionResult> Index(int? repairId = null, string? customerName = null, string? phoneNumber = null, string? notes = null)
        {
            var repairs = await _repairService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();

            ViewBag.Repairs = repairs;
            ViewBag.Categories = categories;
            ViewBag.SelectedRepairId = repairId ?? 0;
            ViewBag.CustomerName = customerName ?? "";
            ViewBag.PhoneNumber = phoneNumber ?? "";
            ViewBag.Notes = notes ?? "";

            // Điền sẵn thông tin khách hàng nếu đã đăng nhập
            if (User.Identity?.IsAuthenticated == true)
            {
                if (string.IsNullOrEmpty(ViewBag.CustomerName))
                {
                    ViewBag.CustomerName = User.FindFirst("FullName")?.Value ?? User.Identity.Name;
                }
            }

            return View();
        }

        // POST: /Booking or /dat-lich
        [HttpPost]
        [Route("Booking")]
        [Route("dat-lich")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(RepairBookingDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CustomerName) || string.IsNullOrWhiteSpace(dto.PhoneNumber))
            {
                ModelState.AddModelError(string.Empty, "Vui lòng nhập đầy đủ họ tên và số điện thoại liên hệ.");
                var repairs = await _repairService.GetAllAsync();
                var categories = await _categoryService.GetAllAsync();
                ViewBag.Repairs = repairs;
                ViewBag.Categories = categories;
                ViewBag.SelectedRepairId = dto.RepairId;
                ViewBag.CustomerName = dto.CustomerName;
                ViewBag.PhoneNumber = dto.PhoneNumber;
                ViewBag.Notes = dto.Notes;
                return View(dto);
            }

            try
            {
                if (User.Identity?.IsAuthenticated == true)
                {
                    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    if (int.TryParse(userIdClaim, out int userId))
                    {
                        dto.UserId = userId;
                    }
                }

                if (!dto.BookingDate.Equals(default) && dto.BookingDate < DateTime.UtcNow.AddMinutes(-30))
                {
                    dto.BookingDate = DateTime.UtcNow;
                }

                dto.Status = "Pending";

                var created = await _bookingService.CreateAsync(dto);
                return RedirectToAction(nameof(Success), new { id = created.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Đã có lỗi xảy ra khi tạo lịch đặt: " + ex.Message);
                var repairs = await _repairService.GetAllAsync();
                var categories = await _categoryService.GetAllAsync();
                ViewBag.Repairs = repairs;
                ViewBag.Categories = categories;
                ViewBag.SelectedRepairId = dto.RepairId;
                ViewBag.CustomerName = dto.CustomerName;
                ViewBag.PhoneNumber = dto.PhoneNumber;
                ViewBag.Notes = dto.Notes;
                return View(dto);
            }
        }

        // GET: /Booking/Success/{id?}
        [HttpGet]
        [Route("Booking/Success/{id?}")]
        [Route("dat-lich/thanh-cong/{id?}")]
        public async Task<IActionResult> Success(int? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                var booking = await _bookingService.GetByIdAsync(id.Value);
                if (booking != null)
                {
                    return View(booking);
                }
            }

            return View(null);
        }
    }
}
