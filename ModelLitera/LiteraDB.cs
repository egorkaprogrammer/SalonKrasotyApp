using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace SalonKrasotyApp.ModelLitera
{
    public class LiteraDB : DbContext
    {
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder o)
        {
            o.UseSqlServer("Data Source=ENOTI;Initial Catalog=Litera;Integrated Security=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Role>().HasIndex(r => r.RoleName).IsUnique();
            mb.Entity<User>().HasIndex(u => u.Login).IsUnique();
            mb.Entity<User>().Property(u => u.IsBlocked).HasDefaultValue(false);
            mb.Entity<User>().Property(u => u.FailedAttempts).HasDefaultValue(0);
            mb.Entity<User>().HasOne(u => u.Role).WithMany(r => r.Users).HasForeignKey(u => u.RoleID);
        }
    }
}