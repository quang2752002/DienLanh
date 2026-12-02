using Dms.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dms.Application.Interfaces
{
    public interface IFeatureService
    {
        Task<IEnumerable<FeatureDto>> GetAllAsync();
        Task<IEnumerable<FeatureDto>> GetActiveFeaturesAsync();
        Task<FeatureDto?> GetByIdAsync(int id);
        Task<FeatureDto> CreateAsync(FeatureDto dto);
        Task<FeatureDto?> UpdateAsync(FeatureDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleActiveAsync(int id);
    }
}
