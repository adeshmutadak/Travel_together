using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;
using Travel_Together.Models;

namespace Travel_Together.Data;

public partial class TravelTogetherDbContext : DbContext
{
    public TravelTogetherDbContext()
    {
    }

    public TravelTogetherDbContext(DbContextOptions<TravelTogetherDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Role> roles { get; set; }

    public virtual DbSet<Trip> trips { get; set; }

    public virtual DbSet<Trip_image> trip_images { get; set; }

    public virtual DbSet<Trip_join> trip_joins { get; set; }

    public virtual DbSet<User> users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=traveltogether;user=root;password=Root@123", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.37-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.name, "name").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.name).HasMaxLength(50);
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.created_by, "created_by");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.current_members).HasDefaultValueSql("'1'");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.destination).HasMaxLength(100);
            entity.Property(e => e.is_deleted).HasDefaultValueSql("'0'");
            entity.Property(e => e.status)
                .HasDefaultValueSql("'OPEN'")
                .HasColumnType("enum('OPEN','FULL','CANCELLED','COMPLETED')");
            entity.Property(e => e.title).HasMaxLength(150);
            entity.Property(e => e.total_expense).HasPrecision(10, 2);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.created_byNavigation).WithMany(p => p.trips)
                .HasForeignKey(d => d.created_by)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("trips_ibfk_1");
        });

        modelBuilder.Entity<Trip_image>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.trip_id, "trip_id");

            entity.Property(e => e.image_url).HasMaxLength(255);
            entity.Property(e => e.is_deleted).HasDefaultValueSql("'0'");
            entity.Property(e => e.uploaded_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.trip).WithMany(p => p.trip_images)
                .HasForeignKey(d => d.trip_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("trip_images_ibfk_1");
        });

        modelBuilder.Entity<Trip_join>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => new { e.trip_id, e.user_id }, "trip_id").IsUnique();

            entity.HasIndex(e => e.user_id, "user_id");

            entity.Property(e => e.is_deleted).HasDefaultValueSql("'0'");
            entity.Property(e => e.joined_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasDefaultValueSql("'PENDING'")
                .HasColumnType("enum('PENDING','APPROVED','REJECTED')");

            entity.HasOne(d => d.trip).WithMany(p => p.trip_joins)
                .HasForeignKey(d => d.trip_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("trip_joins_ibfk_1");

            entity.HasOne(d => d.user).WithMany(p => p.trip_joins)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("trip_joins_ibfk_2");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.email, "email").IsUnique();

            entity.HasIndex(e => e.role_id, "role_id");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.email).HasMaxLength(100);
            entity.Property(e => e.full_name).HasMaxLength(100);
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.is_deleted).HasDefaultValueSql("'0'");
            entity.Property(e => e.password_hash).HasMaxLength(255);
            entity.Property(e => e.photo_url).HasMaxLength(255);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.role).WithMany(p => p.users)
                .HasForeignKey(d => d.role_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("users_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
