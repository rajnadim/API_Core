using API_Core.Models;
using Microsoft.EntityFrameworkCore;

namespace API_Core.DAL
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
