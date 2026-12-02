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
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ReviewService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ReviewDto>> GetAllAsync()
        {
            var items = await _unitOfWork.Reviews.FindAsync(r => r.IsDeleted != true);
            return _mapper.Map<IEnumerable<ReviewDto>>(items.OrderBy(r => r.SortOrder).ThenByDescending(r => r.Created));
        }

        public async Task<IEnumerable<ReviewDto>> GetActiveReviewsAsync()
        {
            var items = await _unitOfWork.Reviews.FindAsync(r => r.IsDeleted != true && r.IsActive);
            return _mapper.Map<IEnumerable<ReviewDto>>(items.OrderBy(r => r.SortOrder).ThenByDescending(r => r.Created));
        }

        public async Task<ReviewDto?> GetByIdAsync(int id)
        {
            var item = await _unitOfWork.Reviews.GetByIdAsync(id);
            if (item == null || item.IsDeleted == true)
            {
                return null;
            }
            return _mapper.Map<ReviewDto>(item);
        }

        public async Task<ReviewDto> CreateAsync(ReviewDto dto)
        {
            var entity = _mapper.Map<Review>(dto);
            entity.Created = DateTime.UtcNow;
            entity.IsDeleted = false;

            await _unitOfWork.Reviews.AddAsync(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<ReviewDto>(entity);
        }

        public async Task<ReviewDto?> UpdateAsync(ReviewDto dto)
        {
            var entity = await _unitOfWork.Reviews.GetByIdAsync(dto.Id);
            if (entity == null || entity.IsDeleted == true)
            {
                return null;
            }

            entity.CustomerName = dto.CustomerName;
            entity.CustomerTitle = dto.CustomerTitle;
            entity.Location = dto.Location;
            entity.ServiceName = dto.ServiceName;
            entity.Rating = dto.Rating;
            entity.Comment = dto.Comment;
            entity.AvatarUrl = dto.AvatarUrl;
            entity.SortOrder = dto.SortOrder;
            entity.IsActive = dto.IsActive;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.Reviews.Update(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<ReviewDto>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Reviews.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return false;
            }

            entity.IsDeleted = true;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.Reviews.Update(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ToggleActiveAsync(int id)
        {
            var entity = await _unitOfWork.Reviews.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return false;
            }

            entity.IsActive = !entity.IsActive;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.Reviews.Update(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
