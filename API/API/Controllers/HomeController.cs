using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace API.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepairService _repairService;
        private readonly ICategoryService _categoryService;
        private readonly IMenuService _menuService;
        private readonly ITipService _tipService;
        private readonly ISlideService _slideService;
        private readonly IReviewService _reviewService;
        private readonly IPricePlanService _pricePlanService;
        private readonly IFeatureService _featureService;
        private readonly IBranchService _branchService;
        private readonly IBrandPartnerService _brandPartnerService;

        public HomeController(
            IRepairService repairService,
            ICategoryService categoryService,
            IMenuService menuService,
            ITipService tipService,
            ISlideService slideService,
            IReviewService reviewService,
            IPricePlanService pricePlanService,
            IFeatureService featureService,
            IBranchService branchService,
            IBrandPartnerService brandPartnerService)
        {
            _repairService = repairService;
            _categoryService = categoryService;
            _menuService = menuService;
            _tipService = tipService;
            _slideService = slideService;
            _reviewService = reviewService;
            _pricePlanService = pricePlanService;
            _featureService = featureService;
            _branchService = branchService;
            _brandPartnerService = brandPartnerService;
        }

        [HttpGet("/")]
        [HttpGet("/Home")]
        [HttpGet("/Home/Index")]
        public async Task<IActionResult> Index()
        {
            if (Request.Path.Value?.StartsWith("/Home", StringComparison.OrdinalIgnoreCase) == true)
            {
                return RedirectPermanent("/");
            }

            ViewBag.Repairs = await _repairService.GetAllAsync();
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Menus = await _menuService.GetTreeAsync();
            ViewBag.Tips = await _tipService.GetAllAsync();
            ViewBag.Slides = await _slideService.GetActiveSlidesAsync();
            ViewBag.Reviews = await _reviewService.GetActiveReviewsAsync();
            ViewBag.PricePlans = await _pricePlanService.GetActivePlansAsync();
            ViewBag.Features = await _featureService.GetActiveFeaturesAsync();
            ViewBag.Branches = await _branchService.GetActiveBranchesAsync();
            ViewBag.Brands = await _brandPartnerService.GetActiveBrandsAsync();
            ViewBag.CanonicalUrl = $"{Request.Scheme}://{Request.Host}/";

            return View();
        }

        [HttpGet("/lien-he")]
        [HttpGet("/Home/Contact")]
        public async Task<IActionResult> Contact()
        {
            if (Request.Path.Value?.StartsWith("/Home/Contact", StringComparison.OrdinalIgnoreCase) == true)
            {
                return RedirectPermanent("/lien-he");
            }

            ViewBag.Branches = await _branchService.GetActiveBranchesAsync();
            ViewBag.Brands = await _brandPartnerService.GetActiveBrandsAsync();
            ViewBag.CanonicalUrl = $"{Request.Scheme}://{Request.Host}/lien-he";
            ViewData["Title"] = "Liên Hệ Trung Tâm Kỹ Thuật DMS Điện Lạnh - Hỗ Trợ 24/7";
            ViewData["MetaDescription"] = "Liên hệ với DMS Điện Lạnh để được hỗ trợ sửa chữa máy lạnh, tủ lạnh, máy giặt tận nhà siêu tốc sau 30 phút. Hotline và Zalo trực tuyến 24/7.";

            return View();
        }

        [HttpGet("/gioi-thieu")]
        [HttpGet("/Home/About")]
        public IActionResult About()
        {
            if (Request.Path.Value?.StartsWith("/Home/About", StringComparison.OrdinalIgnoreCase) == true)
            {
                return RedirectPermanent("/gioi-thieu");
            }

            ViewBag.CanonicalUrl = $"{Request.Scheme}://{Request.Host}/gioi-thieu";
            ViewData["Title"] = "Giới Thiệu Về DMS Điện Lạnh - Uy Tín & Trách Nhiệm Hàng Đầu";
            ViewData["MetaDescription"] = "DMS Điện Lạnh là trung tâm dịch vụ kỹ thuật sửa chữa, bảo dưỡng thiết bị gia đình hàng đầu với hơn 10 năm kinh nghiệm.";

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
