using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Dal;

public partial class TripDbContext : DbContext, IContaxt
{
    public TripDbContext()
    {
    }

    public TripDbContext(DbContextOptions<TripDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Invention> Inventions { get; set; }

    public virtual DbSet<Trip> Trips { get; set; }

    public virtual DbSet<TypeTrip> TypeTrips { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=LAPTOP-06OT2O0L;Initial Catalog=TripDB; Trusted_Connection=True;MultipleActiveResultSets=True;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Invention>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Inventio__3214EC070A303FE8");

            entity.Property(e => e.DateInvent).HasColumnType("date");

            entity.HasOne(d => d.IdTripNavigation).WithMany(p => p.Inventions)
                .HasForeignKey(d => d.IdTrip)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Invention__IdTri__4316F928");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Inventions)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Invention__IdUse__4222D4EF");
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Trips__3214EC07EA9BC36C");

            entity.Property(e => e.Date).HasColumnType("date");
            entity.Property(e => e.Destination).HasMaxLength(50);
            entity.Property(e => e.Picture).HasMaxLength(100);

            entity.HasOne(d => d.IdTypeNavigation).WithMany(p => p.Trips)
                .HasForeignKey(d => d.IdType)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Trips__IdType__3B75D760");
        });

        modelBuilder.Entity<TypeTrip>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TypeTrip__3214EC07833C125C");

            entity.ToTable("TypeTrip");

            entity.Property(e => e.NameType).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07F0B5FD99");

            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FirstHelp).HasMaxLength(5);
            entity.Property(e => e.FirstName).HasMaxLength(20);
            entity.Property(e => e.LastName).HasMaxLength(20);
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
