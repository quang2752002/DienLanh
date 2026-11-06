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
    public class SlideService : ISlideService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SlideService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SlideDto>> GetAllAsync()
        {
            var items = await _unitOfWork.Slides.FindAsync(s => s.IsDeleted != true);
            return _mapper.Map<IEnumerable<SlideDto>>(items.OrderBy(s => s.SortOrder));
        }

        public async Task<IEnumerable<SlideDto>> GetActiveSlidesAsync()
        {
            var items = await _unitOfWork.Slides.FindAsync(s => s.IsDeleted != true && s.IsActive);
            return _mapper.Map<IEnumerable<SlideDto>>(items.OrderBy(s => s.SortOrder));
        }

        public async Task<SlideDto?> GetByIdAsync(int id)
        {
            var item = await _unitOfWork.Slides.GetByIdAsync(id);
            if (item == null || item.IsDeleted == true)
            {
                return null;
            }
            return _mapper.Map<SlideDto>(item);
        }

        public async Task<SlideDto> CreateAsync(SlideDto dto)
        {
            var entity = _mapper.Map<Slide>(dto);
            entity.Created = DateTime.UtcNow;
            entity.IsDeleted = false;

            await _unitOfWork.Slides.AddAsync(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<SlideDto>(entity);
        }

        public async Task<SlideDto?> UpdateAsync(SlideDto dto)
        {
            var entity = await _unitOfWork.Slides.GetByIdAsync(dto.Id);
            if (entity == null || entity.IsDeleted == true)
            {
                return null;
            }

            entity.Title = dto.Title;
            entity.SubTitle = dto.SubTitle;
            entity.BadgeText = dto.BadgeText;
            entity.ImageUrl = dto.ImageUrl;
            entity.ButtonText = dto.ButtonText;
            entity.ButtonLink = dto.ButtonLink;
            entity.SecondaryButtonText = dto.SecondaryButtonText;
            entity.SecondaryButtonLink = dto.SecondaryButtonLink;
            entity.SortOrder = dto.SortOrder;
            entity.IsActive = dto.IsActive;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.Slides.Update(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<SlideDto>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Slides.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return false;
            }

            entity.IsDeleted = true;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.Slides.Update(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> ToggleActiveAsync(int id)
        {
            var entity = await _unitOfWork.Slides.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return false;
            }

            entity.IsActive = !entity.IsActive;
            entity.LastModified = DateTime.UtcNow;

            _unitOfWork.Slides.Update(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
