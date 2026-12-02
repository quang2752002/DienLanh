using Dms.Domain.Entities;
using Dms.Domain.Interfaces;
using Dms.Infrastructure.Persistence;

namespace Dms.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IGenericRepository<Category>? _categories;
        private IGenericRepository<Menu>? _menus;
        private IGenericRepository<SystemSetting>? _systemSettings;
        private IGenericRepository<Repair>? _repairs;
        private IGenericRepository<RepairBooking>? _repairBookings;
        private IGenericRepository<Slide>? _slides;
        private IGenericRepository<Review>? _reviews;
        private IGenericRepository<PricePlan>? _pricePlans;
        private IGenericRepository<Feature>? _features;
        private IGenericRepository<Branch>? _branches;
        private IGenericRepository<BrandPartner>? _brandPartners;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<Category> Categories => 
            _categories ??= new GenericRepository<Category>(_context);

        public IGenericRepository<Menu> Menus => 
            _menus ??= new GenericRepository<Menu>(_context);

        public IGenericRepository<SystemSetting> SystemSettings => 
            _systemSettings ??= new GenericRepository<SystemSetting>(_context);

        public IGenericRepository<Repair> Repairs => 
            _repairs ??= new GenericRepository<Repair>(_context);

        public IGenericRepository<RepairBooking> RepairBookings => 
            _repairBookings ??= new GenericRepository<RepairBooking>(_context);

        public IGenericRepository<Slide> Slides => 
            _slides ??= new GenericRepository<Slide>(_context);

        public IGenericRepository<Review> Reviews => 
            _reviews ??= new GenericRepository<Review>(_context);

        public IGenericRepository<PricePlan> PricePlans => 
            _pricePlans ??= new GenericRepository<PricePlan>(_context);

        public IGenericRepository<Feature> Features => 
            _features ??= new GenericRepository<Feature>(_context);

        public IGenericRepository<Branch> Branches => 
            _branches ??= new GenericRepository<Branch>(_context);

        public IGenericRepository<BrandPartner> BrandPartners => 
            _brandPartners ??= new GenericRepository<BrandPartner>(_context);

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
