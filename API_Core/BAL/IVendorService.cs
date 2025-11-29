using API_Core.Models;

namespace API_Core.BAL
{
    public interface IVendorService
    {
        Task<List<Vendor>> GetAll();
        Task<Vendor?> Get(int id);
        Task<Vendor> Create(Vendor model);
        Task<Vendor> Update(Vendor model);
        Task<bool> Delete(int id);
    }
}
