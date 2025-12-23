using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirstApproach.Models;

public partial class CustomerDetailsDbContext : DbContext
{
    public CustomerDetailsDbContext()
    {
    }

    public CustomerDetailsDbContext(DbContextOptions<CustomerDetailsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(e => e.CustomerAddress)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Customer Address");
            entity.Property(e => e.CustomerEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Customer Email");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Customer Name");
            entity.Property(e => e.CustomerPhoneNumber)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Customer PhoneNumber ");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.Property(e => e.SupplierId).HasColumnName("Supplier Id");
            entity.Property(e => e.SupplierAddress)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Supplier Address");
            entity.Property(e => e.SupplierCity)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Supplier City");
            entity.Property(e => e.SupplierEmail)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("Supplier Email");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Supplier Name");
            entity.Property(e => e.SupplierPhoneNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Supplier Phone Number");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
