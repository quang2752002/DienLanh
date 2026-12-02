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
    public class BrandPartnerService : IBrandPartnerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BrandPartnerService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BrandPartnerDto>> GetAllAsync()
        {
            var items = await _unitOfWork.BrandPartners.FindAsync(b => b.IsDeleted != true);
            return _mapper.Map<IEnumerable<BrandPartnerDto>>(items.OrderBy(b => b.SortOrder).ThenBy(b => b.Name));
        }

        public async Task<IEnumerable<BrandPartnerDto>> GetActiveBrandsAsync()
        {
            var items = await _unitOfWork.BrandPartners.FindAsync(b => b.IsDeleted != true && b.IsActive);
            return _mapper.Map<IEnumerable<BrandPartnerDto>>(items.OrderBy(b => b.SortOrder).ThenBy(b => b.Name));
        }

        public async Task<BrandPartnerDto?> GetByIdAsync(int id)
        {
            var item = await _unitOfWork.BrandPartners.GetByIdAsync(id);
            if (item == null || item.IsDeleted == true)
            {
                return null;
            }
            return _mapper.Map<BrandPartnerDto>(item);
        }

        public async Task<BrandPartnerDto> CreateAsync(BrandPartnerDto dto)
        {
            var entity = _mapper.Map<BrandPartner>(dto);
            entity.Created = DateTime.UtcNow;
            entity.CreatedBy = "System";
            entity.IsDeleted = false;

            await _unitOfWork.BrandPartners.AddAsync(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<BrandPartnerDto>(entity);
        }

        public async Task<BrandPartnerDto?> UpdateAsync(BrandPartnerDto dto)
        {
            var entity = await _unitOfWork.BrandPartners.GetByIdAsync(dto.Id);
            if (entity == null || entity.IsDeleted == true)
            {
                return null;
            }

            entity.Name = dto.Name;
            entity.LogoUrl = dto.LogoUrl;
            entity.WebsiteUrl = dto.WebsiteUrl;
            entity.Description = dto.Description;
            entity.SortOrder = dto.SortOrder;
            entity.IsActive = dto.IsActive;
            entity.LastModified = DateTime.UtcNow;
            entity.LastModifiedBy = "System";

            _unitOfWork.BrandPartners.Update(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<BrandPartnerDto>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.BrandPartners.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return false;
            }

            entity.IsDeleted = true;
            entity.LastModified = DateTime.UtcNow;
            entity.LastModifiedBy = "System";

            _unitOfWork.BrandPartners.Update(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ToggleActiveAsync(int id)
        {
            var entity = await _unitOfWork.BrandPartners.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return false;
            }

            entity.IsActive = !entity.IsActive;
            entity.LastModified = DateTime.UtcNow;
            entity.LastModifiedBy = "System";

            _unitOfWork.BrandPartners.Update(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
