using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data
{
    public class AppDbContext : DbContext
    {

        public DbSet<Customer> Customers { get; set; } = default!;

        public DbSet<Lead> Leads { get; set; } = default!;

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
 
    }
}
