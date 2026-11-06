using Dms.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dms.Application.Interfaces
{
    public interface ISlideService
    {
        Task<IEnumerable<SlideDto>> GetAllAsync();
        Task<IEnumerable<SlideDto>> GetActiveSlidesAsync();
        Task<SlideDto?> GetByIdAsync(int id);
        Task<SlideDto> CreateAsync(SlideDto dto);
        Task<SlideDto?> UpdateAsync(SlideDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleActiveAsync(int id);
    }
}
