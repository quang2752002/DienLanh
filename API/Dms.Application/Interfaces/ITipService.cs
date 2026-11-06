using Dms.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dms.Application.Interfaces
{
    public interface ITipService
    {
        Task<IEnumerable<TipDto>> GetAllAsync();
        Task<TipDto?> GetByIdOrSlugAsync(string idOrSlug);
    }
}
