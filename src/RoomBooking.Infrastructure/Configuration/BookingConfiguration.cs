using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomBooking.Domain.Entities;
using RoomBooking.Domain.Enums;

namespace RoomBooking.Infrastructure.Configuration
{
    public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            ArgumentNullException.ThrowIfNull(builder);
            builder.HasKey(b => b.Id);

            builder.HasIndex(b => new { b.RoomId, b.StartTime, b.EndTime });

            builder.HasOne(p => p.Room)
                .WithMany(c => c.Bookings)
                .HasForeignKey(p => p.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(b => b.UserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(b => b.BookingStatus)
                .HasConversion(
                    status => status.ToString(),
                    value => Enum.Parse<BookingStatus>(value))
                .HasMaxLength(20);
        }
    }
}
