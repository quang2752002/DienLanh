using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        private readonly IWebHostEnvironment _environment;

        public ReviewsController(IReviewService reviewService, IWebHostEnvironment environment)
        {
            _reviewService = reviewService;
            _environment = environment;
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

        [HttpPost("with-avatar")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> CreateWithAvatar([FromForm] ReviewDto dto, [FromForm] IFormFile? avatarFile)
        {
            if (string.IsNullOrWhiteSpace(dto.CustomerName) || string.IsNullOrWhiteSpace(dto.Comment))
            {
                return BadRequest(new { message = "Tên khách hàng và nội dung đánh giá là bắt buộc." });
            }

            if (dto.Rating < 1 || dto.Rating > 5)
                dto.Rating = 5;

            string? savedAvatarPath = null;
            try
            {
                if (avatarFile != null)
                {
                    savedAvatarPath = await SaveAvatarAsync(avatarFile);
                    dto.AvatarUrl = savedAvatarPath;
                }

                var created = await _reviewService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (InvalidDataException ex)
            {
                if (savedAvatarPath != null)
                    DeleteLocalAvatar(savedAvatarPath);
                return BadRequest(new { message = ex.Message });
            }
            catch
            {
                if (savedAvatarPath != null)
                    DeleteLocalAvatar(savedAvatarPath);
                throw;
            }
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

        [HttpPut("{id:int}/with-avatar")]
        [Authorize(AuthenticationSchemes = "Cookies,Identity.Application,JWT_OR_COOKIE", Roles = "Admin")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> UpdateWithAvatar(int id, [FromForm] ReviewDto dto, [FromForm] IFormFile? avatarFile)
        {
            if (string.IsNullOrWhiteSpace(dto.CustomerName) || string.IsNullOrWhiteSpace(dto.Comment))
            {
                return BadRequest(new { message = "Tên khách hàng và nội dung đánh giá là bắt buộc." });
            }

            if (dto.Rating < 1 || dto.Rating > 5)
                dto.Rating = 5;

            var existing = await _reviewService.GetByIdAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Không tìm thấy đánh giá với ID: {id}" });

            string? savedAvatarPath = null;
            ReviewDto? updated;
            try
            {
                dto.Id = id;
                if (avatarFile != null)
                {
                    savedAvatarPath = await SaveAvatarAsync(avatarFile);
                    dto.AvatarUrl = savedAvatarPath;
                }

                updated = await _reviewService.UpdateAsync(dto);
                if (updated == null)
                {
                    if (savedAvatarPath != null)
                        DeleteLocalAvatar(savedAvatarPath);
                    return NotFound(new { message = $"Không tìm thấy đánh giá với ID: {id}" });
                }
            }
            catch (InvalidDataException ex)
            {
                if (savedAvatarPath != null)
                    DeleteLocalAvatar(savedAvatarPath);
                return BadRequest(new { message = ex.Message });
            }
            catch
            {
                if (savedAvatarPath != null)
                    DeleteLocalAvatar(savedAvatarPath);
                throw;
            }

            if (!string.Equals(existing.AvatarUrl, updated.AvatarUrl, StringComparison.OrdinalIgnoreCase))
                DeleteLocalAvatar(existing.AvatarUrl);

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

        private async Task<string> SaveAvatarAsync(IFormFile file)
        {
            if (file.Length <= 0 || file.Length > 5 * 1024 * 1024)
                throw new InvalidDataException("Ảnh đại diện phải có dung lượng tối đa 5 MB.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension == ".jpeg") extension = ".jpg";
            if (extension is not (".jpg" or ".png" or ".webp"))
                throw new InvalidDataException("Chỉ hỗ trợ ảnh JPG, PNG hoặc WEBP.");

            var header = new byte[12];
            await using (var stream = file.OpenReadStream())
            {
                var read = await stream.ReadAsync(header, 0, header.Length);
                var isJpeg = extension == ".jpg" && read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
                var isPng = extension == ".png" && read >= 8 && header.Take(8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
                var isWebp = extension == ".webp" && read >= 12 && header.Take(4).SequenceEqual(new byte[] { 82, 73, 70, 70 }) && header.Skip(8).Take(4).SequenceEqual(new byte[] { 87, 69, 66, 80 });
                if (!isJpeg && !isPng && !isWebp)
                    throw new InvalidDataException("Định dạng file không khớp với ảnh JPG, PNG hoặc WEBP.");
            }

            var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            var uploadDirectory = Path.Combine(webRoot, "uploads", "reviews");
            Directory.CreateDirectory(uploadDirectory);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var destination = Path.Combine(uploadDirectory, fileName);
            await using (var target = System.IO.File.Create(destination))
                await file.CopyToAsync(target);

            return $"/uploads/reviews/{fileName}";
        }

        private void DeleteLocalAvatar(string? avatarUrl)
        {
            const string uploadPrefix = "/uploads/reviews/";
            if (string.IsNullOrWhiteSpace(avatarUrl) || !avatarUrl.StartsWith(uploadPrefix, StringComparison.OrdinalIgnoreCase))
                return;

            var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            var uploadDirectory = Path.GetFullPath(Path.Combine(webRoot, "uploads", "reviews"));
            var filePath = Path.GetFullPath(Path.Combine(webRoot, avatarUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));
            if (filePath.StartsWith(uploadDirectory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}
