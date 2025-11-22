using Microsoft.EntityFrameworkCore;
using ProductWithSliderASPMVC.Models.Entities;

namespace ProductWithSliderASPMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
