using Reservation.Entity;
using AutoMapper;
using Reservation.DTO;

namespace Reservation.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ReservationDto, Reservation.Entity.Reservation>().ReverseMap();

        }
    }
}