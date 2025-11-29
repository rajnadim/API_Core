using API_Core.Models;
using Microsoft.EntityFrameworkCore;

namespace API_Core.DAL
{
    public class VendorRepository : IVendorRepository
    {
        private readonly ApplicationDbContext _context;
        public VendorRepository(ApplicationDbContext context) => _context = context;

        public async Task<List<Vendor>> GetAllAsync() => await _context.Vendors.ToListAsync();

        public async Task<Vendor?> GetByIdAsync(int id) => await _context.Vendors.FindAsync(id);

        public async Task<Vendor> AddAsync(Vendor entity)
        {
            _context.Vendors.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Vendor> UpdateAsync(Vendor entity)
        {
            _context.Vendors.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var vendor = await GetByIdAsync(id);
            if (vendor == null) return false;

            _context.Vendors.Remove(vendor);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
