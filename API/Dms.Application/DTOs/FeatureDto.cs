using System;

namespace Dms.Application.DTOs
{
    public class FeatureDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Icon { get; set; } = "bi-check-circle";
        public string Color { get; set; } = "primary"; // primary, success, info, warning, danger
        public int SortOrder { get; set; } = 1;
        public bool IsActive { get; set; } = true;
        public DateTime? Created { get; set; }
    }
}
