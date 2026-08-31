using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Reservation.DTO;
using Reservation.Entity;
using ReservationEntity = Reservation.Entity.Reservation;

namespace Reservation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationController : ControllerBase
    {
        private readonly ReservationDbcontext dbContext;

        private readonly IMapper mapper;

        public ReservationController(ReservationDbcontext dbContext, IMapper mapper)
        {
            this.dbContext = dbContext;
            this.mapper = mapper;
        }

        
        [HttpGet]
        public IActionResult GetReservations()
        {
            var reservations = dbContext.Reservations.ToList();

            var reservationDto = mapper.Map<List<ReservationDto>>(reservations);

            return Ok(reservationDto);
        }

        
        [HttpGet("{id}")]
        public IActionResult GetReservationById(int id)
        {
            var reservation = dbContext.Reservations.Find(id);

            if (reservation == null)
            {
                return NotFound("Reservation not found.");
            }
            var reservationDto = mapper.Map<ReservationDto>(reservation);

            return Ok(reservationDto);
        }

        [HttpPost]
        public IActionResult CreateReservation([FromBody] ReservationDto reservationDto)
        {
            if (reservationDto == null)
            {
                return BadRequest();
            }

            var reservation = mapper.Map<ReservationEntity>(reservationDto);

            dbContext.Reservations.Add(reservation);
            dbContext.SaveChanges();

            return Ok(reservation);
        }


        [HttpPut("{id}")]
        public IActionResult UpdateReservation(int id, [FromBody] ReservationDto reservationDto)
        {
            if (ReservationDto == null)
            {
                return BadRequest();
            }

            var existingReservation = dbContext.Reservations.Find(id);

            if (existingReservation == null)
            {
                return NotFound("Reservation not found.");
            }

            //existingReservation.Name = ReservationDto.Name;
            //existingReservation.ReservationDate = ReservationDto.ReservationDate;
            //existingReservation.NumberOfGuests = ReservationDto.NumberOfGuests;

            mapper.Map(reservationDto, existingReservation);

            dbContext.SaveChanges();

            return Ok(existingReservation);
        }

        
        [HttpDelete("{id}")]
        public IActionResult DeleteReservation(int id)
        {
            var reservation = dbContext.Reservations.Find(id);

            if (reservation == null)
            {
                return NotFound("Reservation not found.");
            }

            dbContext.Reservations.Remove(reservation);
            dbContext.SaveChanges();

            return Ok("Reservation deleted successfully.");
        }
    }
}