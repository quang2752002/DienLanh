using Dms.Domain.Common;

namespace Dms.Domain.Entities
{
    public class BrandPartner : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public string? WebsiteUrl { get; set; }
        public string? Description { get; set; }
        public int SortOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }
}
