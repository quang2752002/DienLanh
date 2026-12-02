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
    public class BranchService : IBranchService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BranchService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BranchDto>> GetAllAsync()
        {
            var items = await _unitOfWork.Branches.FindAsync(b => b.IsDeleted != true);
            return _mapper.Map<IEnumerable<BranchDto>>(items.OrderBy(b => b.SortOrder).ThenByDescending(b => b.Created));
        }

        public async Task<IEnumerable<BranchDto>> GetActiveBranchesAsync()
        {
            var items = await _unitOfWork.Branches.FindAsync(b => b.IsDeleted != true && b.IsActive);
            return _mapper.Map<IEnumerable<BranchDto>>(items.OrderBy(b => b.SortOrder).ThenByDescending(b => b.Created));
        }

        public async Task<BranchDto?> GetByIdAsync(int id)
        {
            var item = await _unitOfWork.Branches.GetByIdAsync(id);
            if (item == null || item.IsDeleted == true)
            {
                return null;
            }
            return _mapper.Map<BranchDto>(item);
        }

        public async Task<BranchDto> CreateAsync(BranchDto dto)
        {
            var entity = _mapper.Map<Branch>(dto);
            entity.Created = DateTime.UtcNow;
            entity.IsDeleted = false;

            await _unitOfWork.Branches.AddAsync(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<BranchDto>(entity);
        }

        public async Task<BranchDto?> UpdateAsync(BranchDto dto)
        {
            var entity = await _unitOfWork.Branches.GetByIdAsync(dto.Id);
            if (entity == null || entity.IsDeleted == true)
            {
                return null;
            }

            entity.Name = dto.Name;
            entity.Address = dto.Address;
            entity.PhoneNumber = dto.PhoneNumber;
            entity.MapUrl = dto.MapUrl;
            entity.SortOrder = dto.SortOrder;
            entity.IsActive = dto.IsActive;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.Branches.Update(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<BranchDto>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Branches.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return false;
            }

            entity.IsDeleted = true;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.Branches.Update(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ToggleActiveAsync(int id)
        {
            var entity = await _unitOfWork.Branches.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return false;
            }

            entity.IsActive = !entity.IsActive;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.Branches.Update(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
