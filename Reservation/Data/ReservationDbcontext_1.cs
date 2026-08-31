using Microsoft.EntityFrameworkCore;

namespace Reservation.Entity
{
    public class ReservationDbcontext : DbContext
    {
        public ReservationDbcontext(DbContextOptions<ReservationDbcontext> options)
            : base(options)
        {
        }
        public DbSet<Reservation> Reservations { get; set; }
    }
}
