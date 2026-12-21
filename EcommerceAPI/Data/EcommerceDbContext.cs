using EcommerceAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Data
{
    public class EcommerceDbContext : IdentityDbContext<IdentityUser>
    {
        public EcommerceDbContext(DbContextOptions<EcommerceDbContext> options) : base(options)   { }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleProduct> SaleProducts { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Running Shoes" },
                new Category { CategoryId = 2, Name = "Sandals" },
                new Category { CategoryId = 3, Name = "Football Boots" }
            );

            modelBuilder.Entity<Product>().HasQueryFilter(p => !p.IsDeleted);

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, ProductName = "Ultraboost Light", Price = 145, CategoryId = 1 },
                new Product { ProductId = 2, ProductName = "Gel-Nimbus 27", Price = 155, CategoryId = 1 },
                new Product { ProductId = 3, ProductName = "Arizona Sandal", Price = 85, CategoryId = 2 },
                new Product { ProductId = 4, ProductName = "Cushion Vista", Price = 50, CategoryId = 2 },
                new Product { ProductId = 5, ProductName = "Copa Pure 3", Price = 140, CategoryId = 3 },
                new Product { ProductId = 6, ProductName = "Phantom GX 2", Price = 180, CategoryId = 3 }
            );
        }
    }
}
