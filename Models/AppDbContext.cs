using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Brides_Of_Telugu.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Enquiry> Enquiries { get; set; }

    public virtual DbSet<EnquiryService> EnquiryServices { get; set; }

    public virtual DbSet<Location> Locations { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=ls-996583d3c90846c9cc33ee53eb71ac2ed7fe0c23.cfe6k4kc83a0.ap-south-1.rds.amazonaws.com;Database=postgres;Username=heitsadmin;Password=bridesoftelugudb123");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("categories_pkey");

            entity.ToTable("categories");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(100)
                .HasColumnName("category_name");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsTrash)
                .HasDefaultValue(false)
                .HasColumnName("is_trash");
        });

        modelBuilder.Entity<Enquiry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("enquiries_pkey");

            entity.ToTable("enquiries");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BudgetMax)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("budget_max");
            entity.Property(e => e.BudgetMin)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("budget_min");
            entity.Property(e => e.CallbackDate).HasColumnName("callback_date");
            entity.Property(e => e.CallbackTime).HasColumnName("callback_time");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.Comments).HasColumnName("comments");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.EventDate).HasColumnName("event_date");
            entity.Property(e => e.IsTrash)
                .HasDefaultValue(false)
                .HasColumnName("is_trash");
            entity.Property(e => e.LocationId).HasColumnName("location_id");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(15)
                .HasColumnName("mobile_no");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Category).WithMany(p => p.Enquiries)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_enquiries_category");

            entity.HasOne(d => d.Location).WithMany(p => p.Enquiries)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_enquiries_location");
        });

        modelBuilder.Entity<EnquiryService>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("enquiry_services_pkey");

            entity.ToTable("enquiry_services");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.EnquiryId).HasColumnName("enquiry_id");
            entity.Property(e => e.IsTrash)
                .HasDefaultValue(false)
                .HasColumnName("is_trash");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");

            entity.HasOne(d => d.Enquiry).WithMany(p => p.EnquiryServices)
                .HasForeignKey(d => d.EnquiryId)
                .HasConstraintName("fk_enquiry_services_enquiry");

            entity.HasOne(d => d.Service).WithMany(p => p.EnquiryServices)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("fk_enquiry_services_service");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("locations_pkey");

            entity.ToTable("locations");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CityName)
                .HasMaxLength(100)
                .HasColumnName("city_name");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsTrash)
                .HasDefaultValue(false)
                .HasColumnName("is_trash");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("services_pkey");

            entity.ToTable("services");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsTrash)
                .HasDefaultValue(false)
                .HasColumnName("is_trash");
            entity.Property(e => e.ServiceName)
                .HasMaxLength(100)
                .HasColumnName("service_name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
