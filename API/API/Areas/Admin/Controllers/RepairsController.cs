using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Areas.Admin.Controllers
{
    public class RepairsController : AdminBaseController
    {
        private readonly IRepairService _repairService;
        private readonly ICategoryService _categoryService;

        public RepairsController(
            IRepairService repairService,
            ICategoryService categoryService)
        {
            _repairService = repairService;
            _categoryService = categoryService;
        }

        // GET: /Admin/Repairs
        public async Task<IActionResult> Index()
        {
            var repairs = await _repairService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories;
            return View(repairs);
        }
    }
}
