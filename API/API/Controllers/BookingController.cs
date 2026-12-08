using Dms.Application.DTOs;
using API.Services;
using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace API.Controllers
{
    public class BookingController : Controller
    {
        private readonly IRepairBookingService _bookingService;
        private readonly IRepairService _repairService;
        private readonly ICategoryService _categoryService;
        private readonly CustomerAccountService _customers;

        public BookingController(
            IRepairBookingService bookingService,
            IRepairService repairService,
            ICategoryService categoryService, CustomerAccountService customers)
        {
            _bookingService = bookingService;
            _repairService = repairService;
            _categoryService = categoryService;
            _customers = customers;
        }

        /// <summary>
        /// Trang Đặt Lịch chuẩn hóa SEO:
        /// - URL chuẩn chung: /dat-lich
        /// - URL chuẩn theo dịch vụ: /dat-lich/{slug}
        /// - Redirect 301 tự động từ các URL query string cũ như /Booking?repairId=4, /dat-lich?repairId=4, /dat-lich/4
        /// </summary>
        [HttpGet("/dat-lich")]
        [HttpGet("/dat-lich/{slug}")]
        [HttpGet("/Booking")]
        [HttpGet("/Booking/Index")]
        public async Task<IActionResult> Index(
            string? slug = null,
            [FromQuery] int? repairId = null,
            [FromQuery] string? customerName = null,
            [FromQuery] string? phoneNumber = null,
            [FromQuery] string? notes = null)
        {
            var isLegacyBookingRoute = Request.Path.Value?.StartsWith("/Booking", StringComparison.OrdinalIgnoreCase) == true;

            // 1. Chuyển hướng 301 nếu người dùng truy cập /Booking?repairId=X hoặc /dat-lich?repairId=X
            if (repairId.HasValue && repairId.Value > 0)
            {
                var targetRepair = await _repairService.GetByIdAsync(repairId.Value);
                if (targetRepair != null)
                {
                    var cleanSlug = !string.IsNullOrEmpty(targetRepair.Slug)
                        ? targetRepair.Slug
                        : GenerateSlug(targetRepair.Name ?? $"dich-vu-{targetRepair.Id}");

                    var redirectUrl = $"/dat-lich/{cleanSlug}";
                    var queryList = new List<string>();
                    if (!string.IsNullOrWhiteSpace(customerName)) queryList.Add($"customerName={Uri.EscapeDataString(customerName)}");
                    if (!string.IsNullOrWhiteSpace(phoneNumber)) queryList.Add($"phoneNumber={Uri.EscapeDataString(phoneNumber)}");
                    if (!string.IsNullOrWhiteSpace(notes)) queryList.Add($"notes={Uri.EscapeDataString(notes)}");

                    if (queryList.Any())
                    {
                        redirectUrl += "?" + string.Join("&", queryList);
                    }

                    return RedirectPermanent(redirectUrl);
                }

                return RedirectPermanent("/dat-lich");
            }

            // 2. Chuyển hướng 301 nếu người dùng truy cập /Booking hoặc /Booking/Index (không có tham số)
            if (isLegacyBookingRoute && string.IsNullOrWhiteSpace(slug))
            {
                return RedirectPermanent("/dat-lich");
            }

            // 3. Chuyển hướng 301 nếu người dùng truyền ID dạng số vào route (/dat-lich/4)
            if (!string.IsNullOrWhiteSpace(slug) && int.TryParse(slug, out int parsedId))
            {
                var targetRepair = await _repairService.GetByIdAsync(parsedId);
                if (targetRepair != null)
                {
                    var cleanSlug = !string.IsNullOrEmpty(targetRepair.Slug)
                        ? targetRepair.Slug
                        : GenerateSlug(targetRepair.Name ?? $"dich-vu-{targetRepair.Id}");

                    return RedirectPermanent($"/dat-lich/{cleanSlug}");
                }

                return RedirectPermanent("/dat-lich");
            }

            // Lấy danh sách dịch vụ và danh mục
            var repairs = await _repairService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();

            ViewBag.Repairs = repairs;
            ViewBag.Categories = categories;
            ViewBag.CustomerName = customerName ?? "";
            ViewBag.PhoneNumber = phoneNumber ?? "";
            ViewBag.Notes = notes ?? "";

            // 4. Tìm kiếm dịch vụ theo slug chuẩn SEO
            RepairDto? selectedRepair = null;
            if (!string.IsNullOrWhiteSpace(slug))
            {
                selectedRepair = await _repairService.GetBySlugAsync(slug);
                if (selectedRepair == null)
                {
                    selectedRepair = repairs.FirstOrDefault(r =>
                        (r.Slug != null && r.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase)) ||
                        (r.Name != null && GenerateSlug(r.Name).Equals(slug, StringComparison.OrdinalIgnoreCase)));
                }
            }

            if (selectedRepair != null)
            {
                ViewBag.SelectedRepair = selectedRepair;
                ViewBag.SelectedRepairId = selectedRepair.Id;
                ViewData["Title"] = $"Đặt Lịch {selectedRepair.Name} Tại Nhà - DMS Điện Lạnh";
                ViewData["MetaDescription"] = $"Đăng ký dịch vụ {selectedRepair.Name} uy tín, kỹ thuật viên có mặt sau 30 phút, kiểm tra miễn phí, báo giá minh bạch, linh kiện chính hãng.";
                ViewBag.CanonicalUrl = $"{Request.Scheme}://{Request.Host}/dat-lich/{selectedRepair.Slug}";
            }
            else
            {
                ViewBag.SelectedRepairId = 0;
                ViewData["Title"] = "Đặt Lịch Sửa Chữa & Bảo Dưỡng Điện Lạnh Tại Nhà - DMS";
                ViewData["MetaDescription"] = "Đăng ký đặt lịch sửa chữa, bảo dưỡng máy lạnh, tủ lạnh, máy giặt tận nhà. Kỹ thuật viên DMS có mặt sau 30 phút, kiểm tra miễn phí, báo giá trước.";
                ViewBag.CanonicalUrl = $"{Request.Scheme}://{Request.Host}/dat-lich";
            }

            // Điền sẵn thông tin khách hàng nếu đã đăng nhập
            if (User.Identity?.IsAuthenticated == true)
            {
                var customer = await _customers.GetCurrentAsync(User);
                if (string.IsNullOrEmpty(ViewBag.CustomerName))
                {
                    ViewBag.CustomerName = customer?.FullName ?? User.FindFirst("FullName")?.Value ?? User.Identity.Name;
                }
                if (string.IsNullOrEmpty(ViewBag.PhoneNumber)) ViewBag.PhoneNumber = customer?.PhoneNumber ?? "";
            }

            return View();
        }

        // POST: /dat-lich or /Booking
        [HttpPost("/dat-lich")]
        [HttpPost("/dat-lich/{slug}")]
        [HttpPost("/Booking")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(RepairBookingDto dto, string? slug = null)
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
                dto.UserId = null;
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
                await _customers.SaveBookingProfileAsync(User, created);
                return Redirect($"/dat-lich/thanh-cong/{created.Id}");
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

        // GET: /dat-lich/thanh-cong/{id?} or /Booking/Success/{id?}
        [HttpGet("/dat-lich/thanh-cong/{id?}")]
        [HttpGet("/Booking/Success/{id?}")]
        public async Task<IActionResult> Success(int? id)
        {
            // Redirect 301 nếu người dùng truy cập qua /Booking/Success/{id}
            if (Request.Path.Value?.StartsWith("/Booking/Success", StringComparison.OrdinalIgnoreCase) == true)
            {
                return RedirectPermanent(id.HasValue && id.Value > 0 
                    ? $"/dat-lich/thanh-cong/{id.Value}" 
                    : "/dat-lich/thanh-cong");
            }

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

        private static string GenerateSlug(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            var clean = stringBuilder.ToString().Normalize(NormalizationForm.FormC).ToLower();
            clean = clean.Replace("đ", "d").Replace("Đ", "d");
            clean = Regex.Replace(clean, @"[^a-z0-9\s-]", "");
            clean = Regex.Replace(clean, @"\s+", "-").Trim('-');

            return clean;
        }
    }
}
