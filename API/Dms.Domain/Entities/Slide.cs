using Dms.Domain.Common;

namespace Dms.Domain.Entities
{
    public class Slide : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? SubTitle { get; set; }
        public string? BadgeText { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? ButtonText { get; set; }
        public string? ButtonLink { get; set; }
        public string? SecondaryButtonText { get; set; }
        public string? SecondaryButtonLink { get; set; }
        public int SortOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }
}
