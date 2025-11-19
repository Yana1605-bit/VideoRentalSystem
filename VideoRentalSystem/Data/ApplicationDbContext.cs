using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace VideoRentalSystem.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<CustomerData> Customers { get; set; }
        public DbSet<MovieData> Movies { get; set; }
        public DbSet<RentalData> Rentals { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
    }
}
