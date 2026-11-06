using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace API.Areas.Admin.Controllers
{
    public class MenusController : AdminBaseController
    {
        private readonly IMenuService _menuService;

        public MenusController(IMenuService menuService)
        {
            _menuService = menuService;
        }

        // GET: /Admin/Menus
        public async Task<IActionResult> Index()
        {
            var menus = await _menuService.GetAllAsync();
            ViewBag.ParentMenus = menus.Where(m => !m.ParentId.HasValue).ToList();
            return View(menus);
        }
    }
}
