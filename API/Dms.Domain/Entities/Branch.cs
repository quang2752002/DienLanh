using Dms.Domain.Common;

namespace Dms.Domain.Entities
{
    public class Branch : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? MapUrl { get; set; }
        public int SortOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }
}
