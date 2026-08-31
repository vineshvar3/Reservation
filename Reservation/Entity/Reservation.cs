namespace Reservation.Entity
{
    public class Reservation
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateTime ReservationDate { get; set; }

        public int NumberOfGuests { get; set; }
        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public decimal TotalAmount { get; set; }

        public bool IsConfirmed { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}