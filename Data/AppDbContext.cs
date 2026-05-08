using Microsoft.EntityFrameworkCore;
using Project_API_ontwikkeling.Models;

namespace Project_API_ontwikkeling.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<City> Cities { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<FastfoodChain> FastfoodChains { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>()
                .HasOne<Country>()  
                .WithMany()  
                .HasForeignKey(c => c.CountryId);  

            modelBuilder.Entity<FastfoodChain>()
                .HasOne<City>()  
                .WithMany()  
                .HasForeignKey(f => f.CityId);  
        }
    }
}
