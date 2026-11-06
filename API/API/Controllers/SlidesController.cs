using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SlidesController : ControllerBase
    {
        private readonly ISlideService _slideService;

        public SlidesController(ISlideService slideService)
        {
            _slideService = slideService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var slides = await _slideService.GetAllAsync();
            return Ok(slides);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var slides = await _slideService.GetActiveSlidesAsync();
            return Ok(slides);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var slide = await _slideService.GetByIdAsync(id);
            if (slide == null)
            {
                return NotFound(new { message = $"Không tìm thấy Slide với ID: {id}" });
            }
            return Ok(slide);
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] SlideDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.ImageUrl))
            {
                return BadRequest(new { message = "Tiêu đề và đường dẫn ảnh là bắt buộc." });
            }

            var created = await _slideService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] SlideDto dto)
        {
            dto.Id = id;
            var updated = await _slideService.UpdateAsync(dto);
            if (updated == null)
            {
                return NotFound(new { message = $"Không tìm thấy Slide với ID: {id}" });
            }
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _slideService.DeleteAsync(id);
            if (!success)
            {
                return NotFound(new { message = $"Không tìm thấy Slide với ID: {id}" });
            }
            return NoContent();
        }

        [HttpPatch("{id:int}/toggle")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var success = await _slideService.ToggleActiveAsync(id);
            if (!success)
            {
                return NotFound(new { message = $"Không tìm thấy Slide với ID: {id}" });
            }
            return Ok(new { message = "Cập nhật trạng thái hiển thị thành công." });
        }
    }
}
