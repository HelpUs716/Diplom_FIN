using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Учет.Models;

public partial class EnterpriseAssetsDbContext : DbContext
{
    public EnterpriseAssetsDbContext()
    {
    }

    public EnterpriseAssetsDbContext(DbContextOptions<EnterpriseAssetsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Asset> Assets { get; set; }
    public virtual DbSet<Department> Departments { get; set; }
    public virtual DbSet<Repair> Repairs { get; set; }
    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=EnterpriseAssetsDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Asset>(entity =>
        {
            entity.HasIndex(e => e.DepartmentId, "IX_Assets_DepartmentId");
            entity.HasIndex(e => e.InventoryNumber, "IX_Assets_InventoryNumber").IsUnique();
            entity.Property(e => e.AssetTypeName).HasMaxLength(100);
            entity.HasOne(d => d.Department).WithMany(p => p.Assets).HasForeignKey(d => d.DepartmentId);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasIndex(e => e.Id, "IX_Departments_Id");
            entity.HasIndex(e => e.ParentDepartmentId, "IX_Departments_ParentDepartmentId");

            entity.HasOne(d => d.ParentDepartment)
                  .WithMany(p => p.InverseParentDepartment)
                  .HasForeignKey(d => d.ParentDepartmentId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Repair>(entity =>
        {
            entity.HasIndex(e => e.AssetId, "IX_Repairs_AssetId");
            entity.HasOne(d => d.Asset).WithMany(p => p.Repairs).HasForeignKey(d => d.AssetId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}