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
    public class RepairBookingService : IRepairBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IBackgroundTaskQueue _backgroundTaskQueue;

        public RepairBookingService(IUnitOfWork unitOfWork, IMapper mapper, IBackgroundTaskQueue backgroundTaskQueue)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _backgroundTaskQueue = backgroundTaskQueue;
        }

        public async Task<IEnumerable<RepairBookingDto>> GetAllAsync()
        {
            var items = await _unitOfWork.RepairBookings.FindAsync(b => b.IsDeleted != true);
            return _mapper.Map<IEnumerable<RepairBookingDto>>(items.OrderByDescending(b => b.Created ?? DateTime.MinValue));
        }

        public async Task<IEnumerable<RepairBookingDto>> GetByUserIdAsync(int userId)
        {
            var items = await _unitOfWork.RepairBookings.FindAsync(b => b.IsDeleted != true && b.UserId == userId);
            var bookings = _mapper.Map<List<RepairBookingDto>>(items.OrderByDescending(b => b.Created ?? DateTime.MinValue));
            if (bookings.Count == 0) return bookings;

            var repairIds = bookings.Select(b => b.RepairId).Distinct().ToList();
            var repairs = await _unitOfWork.Repairs.FindAsync(r => repairIds.Contains(r.Id));
            var repairNames = repairs.ToDictionary(r => r.Id, r => r.Name);
            foreach (var booking in bookings)
                booking.RepairName = repairNames.GetValueOrDefault(booking.RepairId);
            return bookings;
        }

        public async Task<RepairBookingDto?> GetByIdAsync(int id)
        {
            var item = await _unitOfWork.RepairBookings.GetByIdAsync(id);
            if (item == null || item.IsDeleted == true)
            {
                return null;
            }
            return _mapper.Map<RepairBookingDto>(item);
        }

        public async Task<RepairBookingDto> CreateAsync(RepairBookingDto dto)
        {
            var booking = _mapper.Map<RepairBooking>(dto);
            booking.Created = DateTime.UtcNow;
            booking.IsDeleted = false;
            if (string.IsNullOrWhiteSpace(booking.Status))
            {
                booking.Status = "Pending";
            }

            await _unitOfWork.RepairBookings.AddAsync(booking);
            await _unitOfWork.CompleteAsync();

            var createdBooking = _mapper.Map<RepairBookingDto>(booking);
            await _backgroundTaskQueue.EnqueueAsync((serviceProvider, cancellationToken) =>
                ((IBookingEmailSender)serviceProvider.GetService(typeof(IBookingEmailSender))!)
                    .SendAsync(createdBooking, cancellationToken));
            return createdBooking;
        }

        public async Task<RepairBookingDto?> UpdateStatusAsync(int id, string status)
        {
            var booking = await _unitOfWork.RepairBookings.GetByIdAsync(id);
            if (booking == null || booking.IsDeleted == true)
            {
                return null;
            }

            booking.Status = status;
            booking.LastModified = DateTime.UtcNow;

            _unitOfWork.RepairBookings.Update(booking);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<RepairBookingDto>(booking);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var booking = await _unitOfWork.RepairBookings.GetByIdAsync(id);
            if (booking == null || booking.IsDeleted == true)
            {
                return false;
            }

            booking.IsDeleted = true;
            booking.LastModified = DateTime.UtcNow;

            _unitOfWork.RepairBookings.Update(booking);
            await _unitOfWork.CompleteAsync();

            return true;
        }
    }
}
