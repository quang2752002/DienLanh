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
    public class FeatureService : IFeatureService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FeatureService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FeatureDto>> GetAllAsync()
        {
            var items = await _unitOfWork.Features.FindAsync(f => f.IsDeleted != true);
            return _mapper.Map<IEnumerable<FeatureDto>>(items.OrderBy(f => f.SortOrder).ThenByDescending(f => f.Created));
        }

        public async Task<IEnumerable<FeatureDto>> GetActiveFeaturesAsync()
        {
            var items = await _unitOfWork.Features.FindAsync(f => f.IsDeleted != true && f.IsActive);
            return _mapper.Map<IEnumerable<FeatureDto>>(items.OrderBy(f => f.SortOrder).ThenByDescending(f => f.Created));
        }

        public async Task<FeatureDto?> GetByIdAsync(int id)
        {
            var item = await _unitOfWork.Features.GetByIdAsync(id);
            if (item == null || item.IsDeleted == true)
            {
                return null;
            }
            return _mapper.Map<FeatureDto>(item);
        }

        public async Task<FeatureDto> CreateAsync(FeatureDto dto)
        {
            var entity = _mapper.Map<Feature>(dto);
            entity.Created = DateTime.UtcNow;
            entity.IsDeleted = false;

            await _unitOfWork.Features.AddAsync(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<FeatureDto>(entity);
        }

        public async Task<FeatureDto?> UpdateAsync(FeatureDto dto)
        {
            var entity = await _unitOfWork.Features.GetByIdAsync(dto.Id);
            if (entity == null || entity.IsDeleted == true)
            {
                return null;
            }

            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.Icon = string.IsNullOrWhiteSpace(dto.Icon) ? "bi-check-circle" : dto.Icon;
            entity.Color = string.IsNullOrWhiteSpace(dto.Color) ? "primary" : dto.Color;
            entity.SortOrder = dto.SortOrder;
            entity.IsActive = dto.IsActive;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.Features.Update(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<FeatureDto>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Features.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return false;
            }

            entity.IsDeleted = true;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.Features.Update(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ToggleActiveAsync(int id)
        {
            var entity = await _unitOfWork.Features.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return false;
            }

            entity.IsActive = !entity.IsActive;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.Features.Update(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
