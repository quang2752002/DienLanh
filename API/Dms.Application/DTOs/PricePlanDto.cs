using System;

namespace Dms.Application.DTOs
{
    public class PricePlanDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? SubTitle { get; set; }
        public decimal Price { get; set; }
        public string? PriceUnit { get; set; } = "đ / máy";
        public string? BadgeText { get; set; }
        public bool IsFeatured { get; set; } = false;
        public string? Features { get; set; }
        public string? ButtonText { get; set; } = "Đặt Lịch Ngay";
        public string? ButtonLink { get; set; } = "/#booking";
        public int SortOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
        public DateTime? Created { get; set; }
    }
}
