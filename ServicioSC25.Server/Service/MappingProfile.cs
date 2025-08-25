using AutoMapper;
using Domain;
using Dtos;

namespace ServicioSC25.Server.Service
    
{
    // Heredar de Profile para habilitar CreateMap
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Job, JobDto>().ReverseMap();


        }
    }
}
