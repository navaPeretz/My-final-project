using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Dal;
using DTO.Classes;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace DTO 
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<TypeTripDTO, TypeTrip>().ReverseMap();
            CreateMap<UserDTO, User>().ReverseMap();


            CreateMap<InventionDTO, Invention>();
            CreateMap<Invention, InventionDTO>()
                .ForMember(FN => FN.FullName, opt => opt.MapFrom(src => (src.IdUserNavigation.FirstName + " " + src.IdUserNavigation.LastName)))
                .ForMember(IDT => IDT.DateTrip, opt => opt.MapFrom(src => src.IdTripNavigation.Date))
                .ForMember(Des => Des.DestinationTrip, opt => opt.MapFrom(src => src.IdTripNavigation.Destination));

            CreateMap<TripDTO, Trip>();
            CreateMap<Dal.Trip, TripDTO>()
                .ForMember(dest => dest.NameType, opt => opt.MapFrom(src => src.IdTypeNavigation.NameType))
                .ForMember(firstHelp => firstHelp.IsNeedFirstHelp, opt => opt.MapFrom(src => fHelp(src.Inventions)));
        }

        //If first help is neccesory
        private bool fHelp(ICollection<Invention> inventions)
        {
            foreach (var invention in inventions)
            {
                if (invention.IdUserNavigation.FirstHelp.Equals("true"))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
