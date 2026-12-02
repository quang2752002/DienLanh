using AutoMapper;
using Dms.Application.DTOs;
using Dms.Application.Interfaces;
using Dms.Domain.Entities;
using Dms.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dms.Application.Services
{
    public class SystemSettingService : ISystemSettingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SystemSettingService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<string> GetValueAsync(string key, string defaultValue = "")
        {
            if (string.IsNullOrWhiteSpace(key)) return defaultValue;
            var settings = await _unitOfWork.SystemSettings.FindAsync(s => s.Key == key && s.IsDeleted != true);
            var item = settings.OrderByDescending(s => s.LastModified ?? s.Created).FirstOrDefault();
            return !string.IsNullOrEmpty(item?.Value) ? item.Value : defaultValue;
        }

        public async Task<Dictionary<string, string>> GetValuesAsync(IEnumerable<string> keys)
        {
            var keyList = keys.ToList();
            var settings = await _unitOfWork.SystemSettings.FindAsync(s => keyList.Contains(s.Key) && s.IsDeleted != true);
            var dict = new Dictionary<string, string>();
            foreach (var s in settings)
            {
                dict[s.Key] = s.Value;
            }
            return dict;
        }

        public async Task<Dictionary<string, string>> GetAllSettingsDictionaryAsync()
        {
            var settings = await _unitOfWork.SystemSettings.FindAsync(s => s.IsDeleted != true);
            var dict = new Dictionary<string, string>();
            foreach (var group in settings.GroupBy(s => s.Key))
            {
                var latest = group.OrderByDescending(s => s.LastModified ?? s.Created).First();
                dict[group.Key] = latest.Value;
            }
            return dict;
        }

        public async Task<IEnumerable<SystemSettingDto>> GetAllAsync()
        {
            var settings = await _unitOfWork.SystemSettings.FindAsync(s => s.IsDeleted != true);
            return _mapper.Map<IEnumerable<SystemSettingDto>>(settings.OrderBy(s => s.Key));
        }

        public async Task<SystemSettingDto?> GetByKeyAsync(string key)
        {
            var settings = await _unitOfWork.SystemSettings.FindAsync(s => s.Key == key && s.IsDeleted != true);
            var item = settings.OrderByDescending(s => s.LastModified ?? s.Created).FirstOrDefault();
            return item != null ? _mapper.Map<SystemSettingDto>(item) : null;
        }

        public async Task<SystemSettingDto> SetValueAsync(string key, string value, string? description = null)
        {
            var existingList = (await _unitOfWork.SystemSettings.FindAsync(s => s.Key == key)).ToList();
            SystemSetting existing;
            if (existingList.Any())
            {
                existing = existingList.First();
                existing.Value = value;
                if (!string.IsNullOrEmpty(description))
                {
                    existing.Description = description;
                }
                existing.LastModified = DateTime.UtcNow;
                existing.IsDeleted = false;
                _unitOfWork.SystemSettings.Update(existing);

                for (int i = 1; i < existingList.Count; i++)
                {
                    _unitOfWork.SystemSettings.Delete(existingList[i]);
                }
            }
            else
            {
                existing = new SystemSetting
                {
                    Key = key,
                    Value = value,
                    Description = description,
                    Created = DateTime.UtcNow,
                    CreatedBy = "System",
                    IsDeleted = false
                };
                await _unitOfWork.SystemSettings.AddAsync(existing);
            }

            await _unitOfWork.CompleteAsync();
            return _mapper.Map<SystemSettingDto>(existing);
        }

        public async Task UpdateSettingsAsync(Dictionary<string, string> settings)
        {
            foreach (var kvp in settings)
            {
                var existingList = (await _unitOfWork.SystemSettings.FindAsync(s => s.Key == kvp.Key)).ToList();
                if (existingList.Any())
                {
                    var primary = existingList.First();
                    primary.Value = kvp.Value;
                    primary.LastModified = DateTime.UtcNow;
                    primary.IsDeleted = false;
                    _unitOfWork.SystemSettings.Update(primary);

                    // Xóa triệt để các bản ghi trùng lặp (nếu có)
                    for (int i = 1; i < existingList.Count; i++)
                    {
                        _unitOfWork.SystemSettings.Delete(existingList[i]);
                    }
                }
                else
                {
                    var newSetting = new SystemSetting
                    {
                        Key = kvp.Key,
                        Value = kvp.Value,
                        Created = DateTime.UtcNow,
                        CreatedBy = "System",
                        IsDeleted = false
                    };
                    await _unitOfWork.SystemSettings.AddAsync(newSetting);
                }
            }
            await _unitOfWork.CompleteAsync();
        }
    }
}
