using Dms.Application.DTOs;
using API.Services;
using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RepairBookingsController : ControllerBase
    {
        private readonly IRepairBookingService _bookingService;
        private readonly CustomerAccountService _customers;

        public RepairBookingsController(IRepairBookingService bookingService, CustomerAccountService customers)
        {
            _bookingService = bookingService;
            _customers = customers;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách đăng ký đặt lịch sửa chữa (Dành cho Admin)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var bookings = await _bookingService.GetAllAsync();
            return Ok(bookings);
        }

        /// <summary>
        /// Lấy danh sách đăng ký đặt lịch của người dùng đang đăng nhập
        /// </summary>
        [HttpGet("my-bookings")]
        [Authorize]
        public async Task<IActionResult> GetMyBookings()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Người dùng chưa đăng nhập hợp lệ." });
            }

            var bookings = await _bookingService.GetByUserIdAsync(userId);
            return Ok(bookings);
        }

        /// <summary>
        /// Lấy chi tiết lịch đặt sửa chữa theo ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var booking = await _bookingService.GetByIdAsync(id);
            if (booking == null)
            {
                return NotFound(new { message = $"Không tìm thấy lịch đặt với ID: {id}" });
            }
            return Ok(booking);
        }

        /// <summary>
        /// Người dùng (hoặc khách) đăng ký đặt lịch sửa chữa dịch vụ
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RepairBookingDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Tự động gán UserId nếu người dùng đã đăng nhập và chưa truyền UserId
            dto.UserId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdClaim, out int loggedUserId))
                {
                    dto.UserId = loggedUserId;
                }
            }

            var createdBooking = await _bookingService.CreateAsync(dto);
            await _customers.SaveBookingProfileAsync(User, createdBooking);
            return CreatedAtAction(nameof(GetById), new { id = createdBooking.Id }, createdBooking);
        }

        /// <summary>
        /// Cập nhật trạng thái lịch hẹn (Pending, Confirmed, Completed, Cancelled)
        /// Hỗ trợ cả định dạng chuỗi đơn hoặc đối tượng JSON { status: "..." }
        /// </summary>
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] JsonElement body)
        {
            string? status = null;
            if (body.ValueKind == JsonValueKind.String)
            {
                status = body.GetString();
            }
            else if (body.ValueKind == JsonValueKind.Object && body.TryGetProperty("status", out var prop))
            {
                status = prop.GetString();
            }

            if (string.IsNullOrWhiteSpace(status))
            {
                return BadRequest(new { message = "Trạng thái không được để trống." });
            }

            var updated = await _bookingService.UpdateStatusAsync(id, status);
            if (updated == null)
            {
                return NotFound(new { message = $"Không tìm thấy lịch đặt với ID: {id}" });
            }

            return Ok(updated);
        }

        /// <summary>
        /// Xóa lịch hẹn
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _bookingService.DeleteAsync(id);
            if (!result)
            {
                return NotFound(new { message = $"Không tìm thấy lịch đặt với ID: {id}" });
            }

            return NoContent();
        }
    }
}
