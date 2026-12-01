namespace RoomBooking.Domain.Entities
{
    public class Room
    {
        public int Id { get; set; }

        public string Name { get; set; } = String.Empty;

        public int Price { get; set; }

        public decimal ProcePerHour { get; set; }

        public TimeOnly OpensAt { get; set; }

        public TimeOnly ClosesAt { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
