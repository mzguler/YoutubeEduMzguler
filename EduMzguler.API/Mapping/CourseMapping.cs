using AutoMapper;
using EduMzguler.DTO.DTOs.CourseDtos;
using EduMzguler.Entity.Entities;

namespace EduMzguler.API.Mapping
{
    public class CourseMapping :Profile
    {
        public CourseMapping()
        {
            CreateMap<CreateCourseDto,Course>().ReverseMap();
            CreateMap<UpdateCourseDto,Course>().ReverseMap();
            CreateMap<ResultCourseDto,Course>().ReverseMap();
        }
    }
}
