using AutoMapper;
using EduMzguler.DTO.DTOs.SocialMediaDtos;
using EduMzguler.Entity.Entities;

namespace EduMzguler.API.Mapping
{
    public class SocialMediaMapping :Profile
    {
        public SocialMediaMapping()
        {
            CreateMap<CreateSocialMediaDto,SocialMedia>().ReverseMap();
            CreateMap<UpdateSocialMediaDto,SocialMedia>().ReverseMap();
        }
    }
}
