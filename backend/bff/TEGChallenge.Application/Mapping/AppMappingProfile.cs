using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using TEGChallenge.Application.DTOs;
using AutoMapper;
using TEGChallenge.Domain.Entities;

namespace TEGChallenge.Application.Mapping
{
    public class AppMappingProfile : Profile
    {
        public AppMappingProfile()
        {
            CreateMap<Venue, VenueDto>();
            CreateMap<Event, EventDto>()
                .ForMember(d => d.VenueName, o => o.MapFrom(s => s.Venue!.Name))
                .ForMember(d => d.VenueLocation, o => o.MapFrom(s => s.Venue!.Location));
        }
    }
}
