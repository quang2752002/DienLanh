using Dms.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dms.Application.Interfaces
{
    public interface ISystemSettingService
    {
        Task<string> GetValueAsync(string key, string defaultValue = "");
        Task<Dictionary<string, string>> GetValuesAsync(IEnumerable<string> keys);
        Task<Dictionary<string, string>> GetAllSettingsDictionaryAsync();
        Task<IEnumerable<SystemSettingDto>> GetAllAsync();
        Task<SystemSettingDto?> GetByKeyAsync(string key);
        Task<SystemSettingDto> SetValueAsync(string key, string value, string? description = null);
        Task UpdateSettingsAsync(Dictionary<string, string> settings);
    }
}
