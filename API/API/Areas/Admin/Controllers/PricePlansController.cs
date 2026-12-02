using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Areas.Admin.Controllers
{
    public class PricePlansController : AdminBaseController
    {
        private readonly IPricePlanService _pricePlanService;

        public PricePlansController(IPricePlanService pricePlanService)
        {
            _pricePlanService = pricePlanService;
        }

        // GET: /Admin/Pricing or /Admin/PricePlans
        [HttpGet("/Admin/Pricing")]
        [HttpGet("/Admin/PricePlans")]
        public async Task<IActionResult> Index()
        {
            var plans = await _pricePlanService.GetAllAsync();
            return View(plans);
        }
    }
}
