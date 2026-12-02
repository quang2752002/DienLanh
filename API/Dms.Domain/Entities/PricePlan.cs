using Dms.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dms.Domain.Entities
{
    public class PricePlan : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? SubTitle { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public string? PriceUnit { get; set; } = "đ / máy";
        
        public string? BadgeText { get; set; }
        public bool IsFeatured { get; set; } = false;
        
        /// <summary>
        /// Danh sách các tính năng/ưu điểm, lưu phân tách bằng dấu xuống dòng (\n)
        /// </summary>
        public string? Features { get; set; }
        
        public string? ButtonText { get; set; } = "Đặt Lịch Ngay";
        public string? ButtonLink { get; set; } = "/#booking";
        
        public int SortOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }
}
