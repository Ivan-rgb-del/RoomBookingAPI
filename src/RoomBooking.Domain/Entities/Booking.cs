using RoomBooking.Domain.Enums;

namespace RoomBooking.Domain.Entities
{
    public class Booking
    {
        public int Id { get; set; }

        public int RoomId { get; set; }
        public Room Room { get; set; } = null!;

        public string UserId { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public BookingStatus BookingStatus { get; set; } = BookingStatus.Pendind;
        public DateTime CreatedAt { get; set; }
    }
}
