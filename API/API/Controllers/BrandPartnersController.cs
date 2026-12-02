using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BrandPartnersController : ControllerBase
    {
        private readonly IBrandPartnerService _brandPartnerService;

        public BrandPartnersController(IBrandPartnerService brandPartnerService)
        {
            _brandPartnerService = brandPartnerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var brands = await _brandPartnerService.GetAllAsync();
            return Ok(brands);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var brands = await _brandPartnerService.GetActiveBrandsAsync();
            return Ok(brands);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var brand = await _brandPartnerService.GetByIdAsync(id);
            if (brand == null)
            {
                return NotFound(new { message = $"Không tìm thấy hãng đối tác với ID: {id}" });
            }
            return Ok(brand);
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] BrandPartnerDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.LogoUrl))
            {
                return BadRequest(new { message = "Tên thương hiệu và đường dẫn logo là bắt buộc." });
            }

            var created = await _brandPartnerService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] BrandPartnerDto dto)
        {
            dto.Id = id;
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.LogoUrl))
            {
                return BadRequest(new { message = "Tên thương hiệu và đường dẫn logo là bắt buộc." });
            }

            var updated = await _brandPartnerService.UpdateAsync(dto);
            if (updated == null)
            {
                return NotFound(new { message = $"Không tìm thấy hãng đối tác với ID: {id}" });
            }

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _brandPartnerService.DeleteAsync(id);
            if (!result)
            {
                return NotFound(new { message = $"Không tìm thấy hãng đối tác với ID: {id}" });
            }

            return Ok(new { message = "Xóa thương hiệu đối tác thành công!" });
        }

        [HttpPost("{id:int}/toggle-active")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var result = await _brandPartnerService.ToggleActiveAsync(id);
            if (!result)
            {
                return NotFound(new { message = $"Không tìm thấy hãng đối tác với ID: {id}" });
            }

            return Ok(new { message = "Cập nhật trạng thái hiển thị thành công!" });
        }
    }
}
