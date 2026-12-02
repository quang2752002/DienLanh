using Dms.Domain.Entities;

namespace Dms.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Menu> Menus { get; }
        IGenericRepository<SystemSetting> SystemSettings { get; }
        IGenericRepository<Repair> Repairs { get; }
        IGenericRepository<RepairBooking> RepairBookings { get; }
        IGenericRepository<Slide> Slides { get; }
        IGenericRepository<Review> Reviews { get; }
        IGenericRepository<PricePlan> PricePlans { get; }
        IGenericRepository<Feature> Features { get; }
        IGenericRepository<Branch> Branches { get; }
        IGenericRepository<BrandPartner> BrandPartners { get; }
        Task<int> CompleteAsync();
    }
}
