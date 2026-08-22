using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StayEasy.Catalog.Application.Models;

namespace StayEasy.Catalog.Infrastructure.Data;

public class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options) { }

    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Availability> Availabilities => Set<Availability>();
    public DbSet<Amenity> Amenities => Set<Amenity>();
    public DbSet<HotelAmenity> HotelAmenities => Set<HotelAmenity>();
    public DbSet<Destination> Destinations => Set<Destination>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new HotelConfiguration());
        modelBuilder.ApplyConfiguration(new RoomTypeConfiguration());
        modelBuilder.ApplyConfiguration(new AvailabilityConfiguration());
        modelBuilder.ApplyConfiguration(new AmenityConfiguration());
        modelBuilder.ApplyConfiguration(new HotelAmenityConfiguration());
        modelBuilder.ApplyConfiguration(new DestinationConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}

public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.ToTable("Hotels");
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Name).IsRequired().HasMaxLength(200);
        builder.Property(h => h.City).IsRequired().HasMaxLength(100);
        builder.Property(h => h.Country).IsRequired().HasMaxLength(100);
        builder.Property(h => h.Address).IsRequired().HasMaxLength(300);
        builder.Property(h => h.StarRating).IsRequired();
        builder.Property(h => h.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(h => h.IsFeatured).IsRequired().HasDefaultValue(false);
    }
}

public class RoomTypeConfiguration : IEntityTypeConfiguration<RoomType>
{
    public void Configure(EntityTypeBuilder<RoomType> builder)
    {
        builder.ToTable("RoomTypes");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Name).IsRequired().HasMaxLength(100);
        builder.Property(r => r.PricePerNight).HasPrecision(18, 2);
        builder.Property(r => r.IsActive).IsRequired().HasDefaultValue(true);
        builder.HasOne(r => r.Hotel)
               .WithMany(h => h.RoomTypes)
               .HasForeignKey(r => r.HotelId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class AvailabilityConfiguration : IEntityTypeConfiguration<Availability>
{
    public void Configure(EntityTypeBuilder<Availability> builder)
    {
        builder.ToTable("Availabilities");
        builder.HasKey(a => a.Id);
        builder.HasIndex(a => new { a.RoomTypeId, a.Date }).IsUnique();
        builder.HasOne(a => a.RoomType)
               .WithMany(r => r.Availabilities)
               .HasForeignKey(a => a.RoomTypeId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class AmenityConfiguration : IEntityTypeConfiguration<Amenity>
{
    public void Configure(EntityTypeBuilder<Amenity> builder)
    {
        builder.ToTable("Amenities");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Name).IsRequired().HasMaxLength(100);
    }
}

public class HotelAmenityConfiguration : IEntityTypeConfiguration<HotelAmenity>
{
    public void Configure(EntityTypeBuilder<HotelAmenity> builder)
    {
        builder.ToTable("HotelAmenities");
        builder.HasKey(ha => new { ha.HotelId, ha.AmenityId });
        builder.HasOne(ha => ha.Hotel)
               .WithMany(h => h.HotelAmenities)
               .HasForeignKey(ha => ha.HotelId);
        builder.HasOne(ha => ha.Amenity)
               .WithMany(a => a.HotelAmenities)
               .HasForeignKey(ha => ha.AmenityId);
    }
}

public class DestinationConfiguration : IEntityTypeConfiguration<Destination>
{
    public void Configure(EntityTypeBuilder<Destination> builder)
    {
        builder.ToTable("Destinations");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.City).IsRequired().HasMaxLength(100);
        builder.Property(d => d.Country).IsRequired().HasMaxLength(100);
    }
}
