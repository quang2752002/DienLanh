using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeaturesController : ControllerBase
    {
        private readonly IFeatureService _featureService;

        public FeaturesController(IFeatureService featureService)
        {
            _featureService = featureService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var features = await _featureService.GetAllAsync();
            return Ok(features);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var features = await _featureService.GetActiveFeaturesAsync();
            return Ok(features);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var feature = await _featureService.GetByIdAsync(id);
            if (feature == null)
            {
                return NotFound(new { message = $"Không tìm thấy điểm nổi bật với ID: {id}" });
            }
            return Ok(feature);
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] FeatureDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return BadRequest(new { message = "Tiêu đề lợi thế / cam kết là bắt buộc." });
            }

            var created = await _featureService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] FeatureDto dto)
        {
            dto.Id = id;
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return BadRequest(new { message = "Tiêu đề lợi thế / cam kết là bắt buộc." });
            }

            var updated = await _featureService.UpdateAsync(dto);
            if (updated == null)
            {
                return NotFound(new { message = $"Không tìm thấy điểm nổi bật với ID: {id}" });
            }

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _featureService.DeleteAsync(id);
            if (!result)
            {
                return NotFound(new { message = $"Không tìm thấy điểm nổi bật với ID: {id}" });
            }

            return Ok(new { message = "Xóa thành công!" });
        }

        [HttpPost("{id:int}/toggle-active")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var result = await _featureService.ToggleActiveAsync(id);
            if (!result)
            {
                return NotFound(new { message = $"Không tìm thấy điểm nổi bật với ID: {id}" });
            }

            return Ok(new { message = "Cập nhật trạng thái hiển thị thành công!" });
        }
    }
}
