using Dms.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dms.Domain.Entities
{
    public class Repair : BaseEntity
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Img { get; set; }
        public string? Content { get; set; }
        public string? Slug { get; set; }
        public int? CategoryId { get; set; }

        /// <summary>
        /// Giá niêm yết / Giá gốc dịch vụ (VNĐ)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; }

        /// <summary>
        /// Giá khuyến mãi / Giá sau giảm (VNĐ). Nếu có giá trị và nhỏ hơn Price, sẽ hiển thị giảm giá
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountPrice { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }
    }
}
