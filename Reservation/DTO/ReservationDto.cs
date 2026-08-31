namespace Reservation.DTO
{
    public class ReservationDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime ReservationDate { get; set; }

        public int NumberOfGuests { get; set; }
    }
}