using System;

namespace Dms.Application.DTOs
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerTitle { get; set; }
        public string? Location { get; set; }
        public string? ServiceName { get; set; }
        public int Rating { get; set; } = 5;
        public string Comment { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public int SortOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
        public DateTime? Created { get; set; }
    }
}
