using AutoMapper;
using EduMzguler.DTO.DTOs.BannerDtos;
using EduMzguler.Entity.Entities;

namespace EduMzguler.API.Mapping
{
    public class BannerMapping:Profile
    {
        public BannerMapping()
        {
            CreateMap<CreateBannerDto, Banner>().ReverseMap();
            CreateMap<UpdateBannerDto, Banner>().ReverseMap();
        }
    }
}
