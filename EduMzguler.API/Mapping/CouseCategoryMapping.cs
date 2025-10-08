using AutoMapper;
using EduMzguler.DTO.DTOs.CourseCategoryDto;
using EduMzguler.Entity.Entities;

namespace EduMzguler.API.Mapping
{
    public class CouseCategoryMapping : Profile
    {
        public CouseCategoryMapping()
        {
            CreateMap<CreateCourseCategoryDto, CourseCategory>().ReverseMap();
            CreateMap<UpdateCourseCategoryDto, CourseCategory>().ReverseMap();
            CreateMap<ResultCourseCategoryDto, CourseCategory>().ReverseMap();
        }
    }
}
