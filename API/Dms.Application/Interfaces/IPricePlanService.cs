using Dms.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dms.Application.Interfaces
{
    public interface IPricePlanService
    {
        Task<IEnumerable<PricePlanDto>> GetAllAsync();
        Task<IEnumerable<PricePlanDto>> GetActivePlansAsync();
        Task<PricePlanDto?> GetByIdAsync(int id);
        Task<PricePlanDto> CreateAsync(PricePlanDto dto);
        Task<PricePlanDto?> UpdateAsync(PricePlanDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleActiveAsync(int id);
        Task<bool> ToggleFeaturedAsync(int id);
    }
}
