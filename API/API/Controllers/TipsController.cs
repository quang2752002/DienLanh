using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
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

        // MVC Views
        [HttpGet("/Tips")]
        [HttpGet("/Tips/Index")]
        public async Task<IActionResult> Index()
        {
            var tips = await _tipService.GetAllAsync();
            return View(tips);
        }

        [HttpGet("/Tips/{id}")]
        [HttpGet("/Tips/Details/{id}")]
        public async Task<IActionResult> Details(string id)
        {
            var tip = await _tipService.GetByIdOrSlugAsync(id);
            if (tip == null)
            {
                return NotFound();
            }

            ViewBag.AllTips = await _tipService.GetAllAsync();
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
