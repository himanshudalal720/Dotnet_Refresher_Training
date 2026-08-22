using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StayEasy.Booking.Application.Models;

namespace StayEasy.Booking.Infrastructure.Data;

public class BookingDbContext : DbContext
{
    public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options) { }

    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Booking.Application.Models.Booking> Bookings => Set<Booking.Application.Models.Booking>();
    public DbSet<BookingItem> BookingItems => Set<BookingItem>();
    public DbSet<GuestDetail> GuestDetails => Set<GuestDetail>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Itinerary> Itineraries => Set<Itinerary>();
    public DbSet<ItineraryActivity> ItineraryActivities => Set<ItineraryActivity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CartConfiguration());
        modelBuilder.ApplyConfiguration(new CartItemConfiguration());
        modelBuilder.ApplyConfiguration(new BookingConfiguration());
        modelBuilder.ApplyConfiguration(new BookingItemConfiguration());
        modelBuilder.ApplyConfiguration(new GuestDetailConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentConfiguration());
        modelBuilder.ApplyConfiguration(new ItineraryConfiguration());
        modelBuilder.ApplyConfiguration(new ItineraryActivityConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("Carts");
        builder.HasKey(c => c.Id);
        builder.HasIndex(c => c.UserId);
    }
}

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("CartItems");
        builder.HasKey(ci => ci.Id);
        builder.Property(ci => ci.PricePerNight).HasPrecision(18, 2);
        builder.HasOne(ci => ci.Cart)
               .WithMany(c => c.Items)
               .HasForeignKey(ci => ci.CartId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class BookingConfiguration : IEntityTypeConfiguration<Booking.Application.Models.Booking>
{
    public void Configure(EntityTypeBuilder<Booking.Application.Models.Booking> builder)
    {
        builder.ToTable("Bookings");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.TotalAmount).HasPrecision(18, 2);
        builder.Property(b => b.Status).HasConversion<int>();
    }
}

public class BookingItemConfiguration : IEntityTypeConfiguration<BookingItem>
{
    public void Configure(EntityTypeBuilder<BookingItem> builder)
    {
        builder.ToTable("BookingItems");
        builder.HasKey(bi => bi.Id);
        builder.Property(bi => bi.PricePerNight).HasPrecision(18, 2);
        builder.HasOne(bi => bi.Booking)
               .WithMany(b => b.Items)
               .HasForeignKey(bi => bi.BookingId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class GuestDetailConfiguration : IEntityTypeConfiguration<GuestDetail>
{
    public void Configure(EntityTypeBuilder<GuestDetail> builder)
    {
        builder.ToTable("GuestDetails");
        builder.HasKey(g => g.Id);
        builder.HasOne(g => g.Booking)
               .WithOne(b => b.GuestDetail)
               .HasForeignKey<GuestDetail>(g => g.BookingId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.Status).HasConversion<int>();
        builder.HasOne(p => p.Booking)
               .WithMany(b => b.Payments)
               .HasForeignKey(p => p.BookingId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class ItineraryConfiguration : IEntityTypeConfiguration<Itinerary>
{
    public void Configure(EntityTypeBuilder<Itinerary> builder)
    {
        builder.ToTable("Itineraries");
        builder.HasKey(i => i.Id);
        builder.HasOne(i => i.Booking)
               .WithMany(b => b.Itineraries)
               .HasForeignKey(i => i.BookingId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class ItineraryActivityConfiguration : IEntityTypeConfiguration<ItineraryActivity>
{
    public void Configure(EntityTypeBuilder<ItineraryActivity> builder)
    {
        builder.ToTable("ItineraryActivities");
        builder.HasKey(ia => ia.Id);
        builder.HasOne(ia => ia.Itinerary)
               .WithMany(i => i.Activities)
               .HasForeignKey(ia => ia.ItineraryId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
