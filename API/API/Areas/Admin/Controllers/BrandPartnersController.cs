using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Areas.Admin.Controllers
{
    public class BrandPartnersController : AdminBaseController
    {
        private readonly IBrandPartnerService _brandPartnerService;

        public BrandPartnersController(IBrandPartnerService brandPartnerService)
        {
            _brandPartnerService = brandPartnerService;
        }

        // GET: /Admin/BrandPartners
        [HttpGet("/Admin/BrandPartners")]
        public async Task<IActionResult> Index()
        {
            var brands = await _brandPartnerService.GetAllAsync();
            return View(brands);
        }
    }
}
