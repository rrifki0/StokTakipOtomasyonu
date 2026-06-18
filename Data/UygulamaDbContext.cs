using Microsoft.EntityFrameworkCore;
using StokOtomasyonu.Models;

namespace StokOtomasyonu.Data
{
    public class UygulamaDbContext : DbContext
    {
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=StokOtomasyonu.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Doğrusu burası: ModelBuilder kullandık kralinho
            modelBuilder.Entity<Kategori>().HasData(
                new Kategori { Id = 1, Ad = "Elektronik" },
                new Kategori { Id = 2, Ad = "Giyim" },
                new Kategori { Id = 3, Ad = "Aksesuar" },
                new Kategori { Id = 4, Ad = "Gıda" }
            );
        }
    }
}