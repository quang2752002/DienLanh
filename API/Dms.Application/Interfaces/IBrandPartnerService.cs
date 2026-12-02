using Dms.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dms.Application.Interfaces
{
    public interface IBrandPartnerService
    {
        Task<IEnumerable<BrandPartnerDto>> GetAllAsync();
        Task<IEnumerable<BrandPartnerDto>> GetActiveBrandsAsync();
        Task<BrandPartnerDto?> GetByIdAsync(int id);
        Task<BrandPartnerDto> CreateAsync(BrandPartnerDto dto);
        Task<BrandPartnerDto?> UpdateAsync(BrandPartnerDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleActiveAsync(int id);
    }
}
