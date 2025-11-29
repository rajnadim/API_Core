using API_Core.DAL;
using API_Core.Models;

namespace API_Core.BAL
{
    public class VendorService : IVendorService
    {
        private readonly IVendorRepository _repo;
        public VendorService(IVendorRepository repo) => _repo = repo;

        public Task<List<Vendor>> GetAll() => _repo.GetAllAsync();
        public Task<Vendor?> Get(int id) => _repo.GetByIdAsync(id);
        public Task<Vendor> Create(Vendor model) => _repo.AddAsync(model);
        public Task<Vendor> Update(Vendor model) => _repo.UpdateAsync(model);
        public Task<bool> Delete(int id) => _repo.DeleteAsync(id);
    }
}
