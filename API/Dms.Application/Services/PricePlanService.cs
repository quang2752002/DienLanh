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
    public class PricePlanService : IPricePlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PricePlanService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PricePlanDto>> GetAllAsync()
        {
            var items = await _unitOfWork.PricePlans.FindAsync(p => p.IsDeleted != true);
            return _mapper.Map<IEnumerable<PricePlanDto>>(items.OrderBy(p => p.SortOrder).ThenBy(p => p.Price));
        }

        public async Task<IEnumerable<PricePlanDto>> GetActivePlansAsync()
        {
            var items = await _unitOfWork.PricePlans.FindAsync(p => p.IsDeleted != true && p.IsActive);
            return _mapper.Map<IEnumerable<PricePlanDto>>(items.OrderBy(p => p.SortOrder).ThenBy(p => p.Price));
        }

        public async Task<PricePlanDto?> GetByIdAsync(int id)
        {
            var item = await _unitOfWork.PricePlans.GetByIdAsync(id);
            if (item == null || item.IsDeleted == true)
            {
                return null;
            }
            return _mapper.Map<PricePlanDto>(item);
        }

        public async Task<PricePlanDto> CreateAsync(PricePlanDto dto)
        {
            var entity = _mapper.Map<PricePlan>(dto);
            entity.Created = DateTime.UtcNow;
            entity.IsDeleted = false;

            await _unitOfWork.PricePlans.AddAsync(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<PricePlanDto>(entity);
        }

        public async Task<PricePlanDto?> UpdateAsync(PricePlanDto dto)
        {
            var entity = await _unitOfWork.PricePlans.GetByIdAsync(dto.Id);
            if (entity == null || entity.IsDeleted == true)
            {
                return null;
            }

            entity.Title = dto.Title;
            entity.SubTitle = dto.SubTitle;
            entity.Price = dto.Price;
            entity.PriceUnit = dto.PriceUnit;
            entity.BadgeText = dto.BadgeText;
            entity.IsFeatured = dto.IsFeatured;
            entity.Features = dto.Features;
            entity.ButtonText = dto.ButtonText;
            entity.ButtonLink = dto.ButtonLink;
            entity.SortOrder = dto.SortOrder;
            entity.IsActive = dto.IsActive;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.PricePlans.Update(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<PricePlanDto>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.PricePlans.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return false;
            }

            entity.IsDeleted = true;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.PricePlans.Update(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ToggleActiveAsync(int id)
        {
            var entity = await _unitOfWork.PricePlans.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return false;
            }

            entity.IsActive = !entity.IsActive;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.PricePlans.Update(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ToggleFeaturedAsync(int id)
        {
            var entity = await _unitOfWork.PricePlans.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return false;
            }

            entity.IsFeatured = !entity.IsFeatured;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.PricePlans.Update(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
