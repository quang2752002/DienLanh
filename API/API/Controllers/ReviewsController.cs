using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reviews = await _reviewService.GetAllAsync();
            return Ok(reviews);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var reviews = await _reviewService.GetActiveReviewsAsync();
            return Ok(reviews);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var review = await _reviewService.GetByIdAsync(id);
            if (review == null)
            {
                return NotFound(new { message = $"Không tìm thấy đánh giá với ID: {id}" });
            }
            return Ok(review);
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] ReviewDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CustomerName) || string.IsNullOrWhiteSpace(dto.Comment))
            {
                return BadRequest(new { message = "Tên khách hàng và nội dung đánh giá là bắt buộc." });
            }

            if (dto.Rating < 1 || dto.Rating > 5)
            {
                dto.Rating = 5;
            }

            var created = await _reviewService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] ReviewDto dto)
        {
            dto.Id = id;
            if (string.IsNullOrWhiteSpace(dto.CustomerName) || string.IsNullOrWhiteSpace(dto.Comment))
            {
                return BadRequest(new { message = "Tên khách hàng và nội dung đánh giá là bắt buộc." });
            }

            if (dto.Rating < 1 || dto.Rating > 5)
            {
                dto.Rating = 5;
            }

            var updated = await _reviewService.UpdateAsync(dto);
            if (updated == null)
            {
                return NotFound(new { message = $"Không tìm thấy đánh giá với ID: {id}" });
            }
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _reviewService.DeleteAsync(id);
            if (!success)
            {
                return NotFound(new { message = $"Không tìm thấy đánh giá với ID: {id}" });
            }
            return Ok(new { success = true, message = "Đã xóa đánh giá thành công." });
        }

        [HttpPost("{id:int}/toggle-active")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var success = await _reviewService.ToggleActiveAsync(id);
            if (!success)
            {
                return NotFound(new { message = $"Không tìm thấy đánh giá với ID: {id}" });
            }
            return Ok(new { success = true, message = "Đã cập nhật trạng thái hiển thị." });
        }
    }
}
