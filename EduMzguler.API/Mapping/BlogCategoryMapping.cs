using AutoMapper;
using EduMzguler.DTO.DTOs.BlogCategoryDto;
using EduMzguler.Entity.Entities;

namespace EduMzguler.API.Mapping
{
    public class BlogCategoryMapping:Profile
    {
        public BlogCategoryMapping()
        {
            CreateMap<CreateBlogCategoryDto,BlogCategory>().ReverseMap();
            CreateMap<UpdateBlogCategoryDto,BlogCategory>().ReverseMap();
            CreateMap<ResultBlogCategoryDto,BlogCategory>().ReverseMap();
        }
    }
}
