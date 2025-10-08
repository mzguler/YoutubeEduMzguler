using AutoMapper;
using EduMzguler.DTO.DTOs.AboutDtos;
using EduMzguler.Entity.Entities;

namespace EduMzguler.API.Mapping
{
    public class AboutMapping : Profile
    {
        public AboutMapping()
        {
            CreateMap<CreateAboutDto, About>().ReverseMap();
            CreateMap<UpdateAboutDto, About>().ReverseMap();
        }
    }
}
