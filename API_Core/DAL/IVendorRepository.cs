using API_Core.Models;

namespace API_Core.DAL
{
    public interface IVendorRepository
    {
        Task<List<Vendor>> GetAllAsync();
        Task<Vendor?> GetByIdAsync(int id);
        Task<Vendor> AddAsync(Vendor entity);
        Task<Vendor> UpdateAsync(Vendor entity);
        Task<bool> DeleteAsync(int id);
    }
}
