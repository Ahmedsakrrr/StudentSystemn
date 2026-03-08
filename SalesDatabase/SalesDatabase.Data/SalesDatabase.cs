using Microsoft.EntityFrameworkCore;
using SalesDatabase.SalesDatabase.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalesDatabase.SalesDatabase.Data
{
    internal class SalesDatabase:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Integrated Security=True;initial Catalog = SalesDatabase;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Sale> Sales { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Product)
                .WithMany(p => p.Sales)
                .HasForeignKey(s => s.ProductId);
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Customer)
                .WithMany(c => c.Sales)
                .HasForeignKey(s => s.CustomerId);
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Store)
                .WithMany(st => st.Sales)
                .HasForeignKey(s => s.StoreId);
            modelBuilder.Entity<Sale>()
                .HasKey(s => s.SaleId);
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.ProductId);
                entity.Property(p => p.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(true);
                entity.Property(p => p.Price)
                    .HasColumnType("decimal(18,2)");
                    
            });
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(p => p.CustomerId);
                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(true);
                entity.Property(c => c.Email)
                .HasMaxLength(80)
                .IsUnicode(false);

            });
            modelBuilder.Entity<Store>(entity =>
            {
                entity.HasKey(s => s.StoreId);
                entity.Property(s => s.Name)
                    .IsRequired()
                    .HasMaxLength(80)
                    .IsUnicode(true);
            });


        }

    }
}
