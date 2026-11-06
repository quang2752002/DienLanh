using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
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

        public HomeController(
            IRepairService repairService,
            ICategoryService categoryService,
            IMenuService menuService,
            ITipService tipService,
            ISlideService slideService)
        {
            _repairService = repairService;
            _categoryService = categoryService;
            _menuService = menuService;
            _tipService = tipService;
            _slideService = slideService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Repairs = await _repairService.GetAllAsync();
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Menus = await _menuService.GetTreeAsync();
            ViewBag.Tips = await _tipService.GetAllAsync();
            ViewBag.Slides = await _slideService.GetActiveSlidesAsync();
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
