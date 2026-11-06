using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Areas.Admin.Controllers
{
    public class SlidesController : AdminBaseController
    {
        private readonly ISlideService _slideService;

        public SlidesController(ISlideService slideService)
        {
            _slideService = slideService;
        }

        // GET: /Admin/Slides
        [HttpGet("/Admin/Slides")]
        public async Task<IActionResult> Index()
        {
            var slides = await _slideService.GetAllAsync();
            return View(slides);
        }
    }
}
