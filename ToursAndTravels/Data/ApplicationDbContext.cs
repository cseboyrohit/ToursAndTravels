using Microsoft.EntityFrameworkCore;
using ToursAndTravels.Models;

namespace ToursAndTravels.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Booking> Bookings { get; set; }
    }
}
