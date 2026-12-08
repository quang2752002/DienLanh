using Dms.Application.Interfaces;
using Dms.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace API.Areas.Admin.Controllers
{
    public class SettingsController : AdminBaseController
    {
        private readonly ISystemSettingService _settingService;

        public SettingsController(ISystemSettingService settingService)
        {
            _settingService = settingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var dict = await _settingService.GetAllSettingsDictionaryAsync();
            return View(dict);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Dictionary<string, string> settings)
        {
            if (settings != null && settings.Count > 0)
            {
                if (settings.TryGetValue(SystemSettingKeys.SmtpPassword, out var smtpPassword) && string.IsNullOrWhiteSpace(smtpPassword))
                    settings.Remove(SystemSettingKeys.SmtpPassword);

                await _settingService.UpdateSettingsAsync(settings);
                TempData["SuccessMessage"] = "Cập nhật thông tin cấu hình hệ thống thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
