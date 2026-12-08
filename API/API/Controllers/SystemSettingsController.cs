using Dms.Application.Common;
using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Dms.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Controllers
{
    public class SystemSettingsController : BaseApiController
    {
        private readonly ISystemSettingService _settingService;

        public SystemSettingsController(ISystemSettingService settingService)
        {
            _settingService = settingService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = (await _settingService.GetAllAsync())
                .Where(setting => setting.Key != SystemSettingKeys.SmtpPassword)
                .ToList();
            var dict = await _settingService.GetAllSettingsDictionaryAsync();
            dict.Remove(SystemSettingKeys.SmtpPassword);
            return Ok(new { list, dict });
        }

        [HttpGet("{key}")]
        public async Task<IActionResult> GetByKey(string key)
        {
            var item = await _settingService.GetByKeyAsync(key);
            if (item == null)
            {
                return NotFound(new { message = $"Không tìm thấy cài đặt với key: {key}" });
            }
            if (key == SystemSettingKeys.SmtpPassword)
                item.Value = string.Empty;
            return Ok(item);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SaveSetting([FromBody] SystemSettingDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Key))
            {
                return BadRequest(new { message = "Key không được để trống." });
            }

            var result = await _settingService.SetValueAsync(dto.Key, dto.Value, dto.Description);
            if (dto.Key == SystemSettingKeys.SmtpPassword)
                result.Value = string.Empty;
            return Ok(new { success = true, data = result });
        }

        [HttpPost("batch")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateBatch([FromBody] Dictionary<string, string> settings)
        {
            if (settings == null || settings.Count == 0)
            {
                return BadRequest(new { message = "Dữ liệu cấu hình không hợp lệ." });
            }

            await _settingService.UpdateSettingsAsync(settings);
            return Ok(new { success = true, message = "Cập nhật cấu hình hệ thống thành công." });
        }
    }
}
