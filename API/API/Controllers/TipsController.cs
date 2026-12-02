using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace API.Controllers
{
    public class TipsController : Controller
    {
        private readonly ITipService _tipService;

        public TipsController(ITipService tipService)
        {
            _tipService = tipService;
        }

        /// <summary>
        /// Trang danh sách Cẩm nang & Mẹo vặt chuẩn hóa SEO:
        /// - URL chuẩn SEO: /cam-nang
        /// - Redirect 301 từ URL cũ /Tips, /Tips/Index
        /// </summary>
        [HttpGet("/cam-nang")]
        [HttpGet("/Tips")]
        [HttpGet("/Tips/Index")]
        public async Task<IActionResult> Index()
        {
            if (Request.Path.Value?.StartsWith("/Tips", StringComparison.OrdinalIgnoreCase) == true)
            {
                return RedirectPermanent("/cam-nang");
            }

            var tips = await _tipService.GetAllAsync();
            ViewData["Title"] = "Cẩm Nang & Mẹo Vặt Điện Lạnh Tiết Kiệm - DMS";
            ViewData["MetaDescription"] = "Chia sẻ kiến thức sử dụng máy lạnh, tủ lạnh, máy giặt bền đẹp, cách tự vệ sinh lưới lọc và dấu hiệu nhận biết sự cố điện lạnh tại nhà.";
            ViewBag.CanonicalUrl = $"{Request.Scheme}://{Request.Host}/cam-nang";

            return View(tips);
        }

        /// <summary>
        /// Trang chi tiết bài viết cẩm nang chuẩn SEO:
        /// - URL chuẩn SEO: /cam-nang/{slug}
        /// - Redirect 301 từ URL cũ /Tips/{id}, /Tips/Details/{id}
        /// </summary>
        [HttpGet("/cam-nang/{slug}")]
        [HttpGet("/Tips/{id}")]
        [HttpGet("/Tips/Details/{id}")]
        public async Task<IActionResult> Details(string? slug, string? id)
        {
            var lookupKey = !string.IsNullOrWhiteSpace(slug) ? slug : id;
            if (string.IsNullOrWhiteSpace(lookupKey))
            {
                return NotFound();
            }

            var tip = await _tipService.GetByIdOrSlugAsync(lookupKey);
            if (tip == null)
            {
                return NotFound();
            }

            var canonicalSlug = !string.IsNullOrEmpty(tip.Slug) ? tip.Slug : tip.Id;

            // Nếu truy cập qua link cũ /Tips/... hoặc slug không khớp slug chuẩn -> 301 Redirect
            if (Request.Path.Value?.StartsWith("/Tips", StringComparison.OrdinalIgnoreCase) == true ||
                (!string.IsNullOrEmpty(tip.Slug) && !lookupKey.Equals(tip.Slug, StringComparison.OrdinalIgnoreCase)))
            {
                return RedirectPermanent($"/cam-nang/{canonicalSlug}");
            }

            ViewBag.AllTips = await _tipService.GetAllAsync();
            ViewBag.CanonicalUrl = $"{Request.Scheme}://{Request.Host}/cam-nang/{canonicalSlug}";
            ViewData["Title"] = $"{tip.Title} - DMS Cẩm Nang";
            ViewData["MetaDescription"] = tip.ShortDescription;

            return View(tip);
        }

        // REST API endpoints for AJAX calls
        [HttpGet("/api/Tips")]
        public async Task<IActionResult> ApiGetAll()
        {
            var tips = await _tipService.GetAllAsync();
            return Ok(tips);
        }

        [HttpGet("/api/Tips/{id}")]
        public async Task<IActionResult> ApiGetById(string id)
        {
            var tip = await _tipService.GetByIdOrSlugAsync(id);
            if (tip == null)
            {
                return NotFound(new { message = $"Không tìm thấy mẹo vặt với ID hoặc Slug: {id}" });
            }
            return Ok(tip);
        }
    }
}
