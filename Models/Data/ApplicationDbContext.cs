using Microsoft.EntityFrameworkCore;
using SanadSystem.Models;

namespace SanadSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // هنا نقوم بتعريف الجداول
        public DbSet<Initiative> Initiatives { get; set; }
        public DbSet<Volunteer> Volunteers { get; set; }
    }
}