using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace API.Controllers
{
    public class RepairController : Controller
    {
        private readonly IRepairService _repairService;
        private readonly ICategoryService _categoryService;

        public RepairController(IRepairService repairService, ICategoryService categoryService)
        {
            _repairService = repairService;
            _categoryService = categoryService;
        }

        /// <summary>
        /// Trang danh sách tất cả dịch vụ sửa chữa:
        /// - URL chuẩn SEO: /dich-vu
        /// - Redirect 301 từ URL cũ /repair, /repair/index
        /// </summary>
        [HttpGet("/dich-vu")]
        [HttpGet("/repair")]
        [HttpGet("/repair/index")]
        public async Task<IActionResult> Index()
        {
            if (Request.Path.Value?.StartsWith("/repair", StringComparison.OrdinalIgnoreCase) == true)
            {
                return RedirectPermanent("/dich-vu");
            }

            var repairs = await _repairService.GetAllAsync();
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewData["Title"] = "Tất Cả Dịch Vụ Sửa Chữa & Bảo Dưỡng Điện Lạnh - DMS";
            ViewData["MetaDescription"] = "Tổng hợp đầy đủ dịch vụ sửa máy lạnh, tủ lạnh, máy giặt, điều hòa âm trần với bảng giá công khai, kỹ thuật viên có mặt sau 30 phút.";
            ViewBag.CanonicalUrl = $"{Request.Scheme}://{Request.Host}/dich-vu";

            return View(repairs);
        }

        /// <summary>
        /// Trang chi tiết dịch vụ chuẩn hóa SEO theo Slug:
        /// - URL chuẩn SEO: /dich-vu/{slug}
        /// - Redirect 301 từ URL cũ: /repair/{slug}, /repair/details/{slug}, /repair/details?id=4, /dich-vu/4
        /// </summary>
        [HttpGet("/dich-vu/{slug}")]
        [HttpGet("/repair/{slug}")]
        [HttpGet("/repair/details/{slug}")]
        [HttpGet("/repair/details")]
        public async Task<IActionResult> Details(string? slug, [FromQuery] int? id)
        {
            if (string.IsNullOrWhiteSpace(slug) && id.HasValue)
            {
                slug = id.Value.ToString();
            }

            if (string.IsNullOrWhiteSpace(slug))
            {
                return NotFound();
            }

            RepairDto? repair = null;

            // 1. Kiểm tra nếu tham số truyền vào là ID số (VD: /repair/details/4 hoặc slug="4")
            if (int.TryParse(slug, out int parsedId))
            {
                repair = await _repairService.GetByIdAsync(parsedId);
                // Chuyển hướng vĩnh viễn 301 sang link SEO chuẩn /dich-vu/{targetSlug}
                if (repair != null)
                {
                    var targetSlug = !string.IsNullOrEmpty(repair.Slug) ? repair.Slug : GenerateSlug(repair.Name ?? $"dich-vu-{repair.Id}");
                    return RedirectPermanent($"/dich-vu/{targetSlug}");
                }
            }

            // 2. Tìm theo Slug chuẩn trong database
            if (repair == null)
            {
                repair = await _repairService.GetBySlugAsync(slug);
            }

            // 3. Fallback: quét danh sách đối chiếu slug hoặc tạo slug từ Name
            if (repair == null)
            {
                var all = await _repairService.GetAllAsync();
                repair = all.FirstOrDefault(r =>
                    (r.Slug != null && r.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase)) ||
                    (r.Name != null && GenerateSlug(r.Name).Equals(slug, StringComparison.OrdinalIgnoreCase))
                );
            }

            if (repair == null)
            {
                return NotFound();
            }

            // Đảm bảo slug của bài viết luôn tồn tại
            if (string.IsNullOrEmpty(repair.Slug) && !string.IsNullOrEmpty(repair.Name))
            {
                repair.Slug = GenerateSlug(repair.Name);
            }

            // 4. Nếu người dùng truy cập bằng link cũ /repair/... -> Chuyển hướng 301 sang /dich-vu/{repair.Slug}
            if (Request.Path.Value?.StartsWith("/repair", StringComparison.OrdinalIgnoreCase) == true)
            {
                return RedirectPermanent($"/dich-vu/{repair.Slug}");
            }

            ViewBag.AllRepairs = await _repairService.GetAllAsync();
            ViewBag.CanonicalUrl = $"{Request.Scheme}://{Request.Host}/dich-vu/{repair.Slug}";

            return View(repair);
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
