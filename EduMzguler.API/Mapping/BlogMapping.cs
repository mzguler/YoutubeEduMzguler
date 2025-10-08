using AutoMapper;
using EduMzguler.DTO.DTOs.BlogDtos;
using EduMzguler.Entity.Entities;

namespace EduMzguler.API.Mapping
{
    public class BlogMapping:Profile
    {
        public BlogMapping()
        {
            CreateMap<CreateBlogDto, Blog>().ReverseMap();
            CreateMap<UpdateBlogDto, Blog>().ReverseMap();
            CreateMap<ResultBlogDto, Blog>().ReverseMap();
        }
    }
}
