using Dms.Domain.Common;

namespace Dms.Domain.Entities
{
    public class Feature : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Icon { get; set; } = "bi-check-circle";
        public string Color { get; set; } = "primary"; // primary, success, info, warning, danger
        public int SortOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }
}
