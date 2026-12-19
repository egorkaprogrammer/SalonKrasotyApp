using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace SalonKrasotyApp.ModelEF
{
    public class BeautySalonDB : DbContext
    {
        public DbSet<Manufacturer> Manufacturer { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<ProductSale> ProductSale { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseLazyLoadingProxies()
                   .UseSqlServer("Data Source=ENOTI;Initial Catalog=BeautySalonDB;Integrated Security=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Manufacturer>().Property(m => m.StartDate).HasColumnType("date");

            mb.Entity<Product>(e =>
            {
                e.Property(p => p.Title).HasMaxLength(100);
                e.Property(p => p.Cost).HasColumnType("money");
                e.Property(p => p.MainImagePath).HasMaxLength(1000);
                e.HasOne(p => p.Manufacturer).WithMany(m => m.Products)
                 .HasForeignKey(p => p.ManufacturerID).OnDelete(DeleteBehavior.ClientSetNull);
            });

            mb.Entity<ProductSale>(e =>
            {
                e.HasOne(s => s.Product).WithMany(p => p.ProductSale)
                 .HasForeignKey(s => s.ProductID).OnDelete(DeleteBehavior.Restrict);
            });

            // многие-ко-многим через существующую таблицу AttachedProduct
            mb.Entity<Product>()
              .HasMany(p => p.Product1)
              .WithMany(p => p.Product2)
              .UsingEntity<Dictionary<string, object>>(
                  "AttachedProduct",
                  r => r.HasOne<Product>().WithMany().HasForeignKey("AttachedProductID"),
                  l => l.HasOne<Product>().WithMany().HasForeignKey("MainProductID"));
        }
    }
}