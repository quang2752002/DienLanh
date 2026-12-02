using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BranchesController : ControllerBase
    {
        private readonly IBranchService _branchService;

        public BranchesController(IBranchService branchService)
        {
            _branchService = branchService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var branches = await _branchService.GetAllAsync();
            return Ok(branches);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var branches = await _branchService.GetActiveBranchesAsync();
            return Ok(branches);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var branch = await _branchService.GetByIdAsync(id);
            if (branch == null)
            {
                return NotFound(new { message = $"Không tìm thấy chi nhánh với ID: {id}" });
            }
            return Ok(branch);
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] BranchDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Address))
            {
                return BadRequest(new { message = "Tên khu vực / chi nhánh và địa chỉ là bắt buộc." });
            }

            var created = await _branchService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] BranchDto dto)
        {
            dto.Id = id;
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Address))
            {
                return BadRequest(new { message = "Tên khu vực / chi nhánh và địa chỉ là bắt buộc." });
            }

            var updated = await _branchService.UpdateAsync(dto);
            if (updated == null)
            {
                return NotFound(new { message = $"Không tìm thấy chi nhánh với ID: {id}" });
            }

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _branchService.DeleteAsync(id);
            if (!result)
            {
                return NotFound(new { message = $"Không tìm thấy chi nhánh với ID: {id}" });
            }

            return Ok(new { message = "Xóa thành công!" });
        }

        [HttpPost("{id:int}/toggle-active")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var result = await _branchService.ToggleActiveAsync(id);
            if (!result)
            {
                return NotFound(new { message = $"Không tìm thấy chi nhánh với ID: {id}" });
            }

            return Ok(new { message = "Cập nhật trạng thái hiển thị thành công!" });
        }
    }
}
