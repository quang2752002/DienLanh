using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PricePlansController : ControllerBase
    {
        private readonly IPricePlanService _pricePlanService;

        public PricePlansController(IPricePlanService pricePlanService)
        {
            _pricePlanService = pricePlanService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var plans = await _pricePlanService.GetAllAsync();
            return Ok(plans);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var plans = await _pricePlanService.GetActivePlansAsync();
            return Ok(plans);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var plan = await _pricePlanService.GetByIdAsync(id);
            if (plan == null)
            {
                return NotFound(new { message = $"Không tìm thấy gói bảng giá với ID: {id}" });
            }
            return Ok(plan);
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] PricePlanDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return BadRequest(new { message = "Tiêu đề gói dịch vụ là bắt buộc." });
            }

            var created = await _pricePlanService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] PricePlanDto dto)
        {
            dto.Id = id;
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return BadRequest(new { message = "Tiêu đề gói dịch vụ là bắt buộc." });
            }

            var updated = await _pricePlanService.UpdateAsync(dto);
            if (updated == null)
            {
                return NotFound(new { message = $"Không tìm thấy gói bảng giá với ID: {id}" });
            }
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _pricePlanService.DeleteAsync(id);
            if (!success)
            {
                return NotFound(new { message = $"Không tìm thấy gói bảng giá với ID: {id}" });
            }
            return Ok(new { success = true, message = "Đã xóa gói bảng giá thành công." });
        }

        [HttpPost("{id:int}/toggle-active")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var success = await _pricePlanService.ToggleActiveAsync(id);
            if (!success)
            {
                return NotFound(new { message = $"Không tìm thấy gói bảng giá với ID: {id}" });
            }
            return Ok(new { success = true, message = "Đã cập nhật trạng thái hiển thị." });
        }

        [HttpPost("{id:int}/toggle-featured")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> ToggleFeatured(int id)
        {
            var success = await _pricePlanService.ToggleFeaturedAsync(id);
            if (!success)
            {
                return NotFound(new { message = $"Không tìm thấy gói bảng giá với ID: {id}" });
            }
            return Ok(new { success = true, message = "Đã cập nhật trạng thái nổi bật." });
        }
    }
}
