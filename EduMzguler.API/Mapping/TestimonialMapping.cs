using AutoMapper;
using EduMzguler.DTO.DTOs.TestimonialDtos;
using EduMzguler.Entity.Entities;

namespace EduMzguler.API.Mapping
{
    public class TestimonialMapping:Profile
    {
        public TestimonialMapping()
        {
            CreateMap<CreateTestimonialDto,Testimonial>().ReverseMap();
            CreateMap<UpdateTestimonialDto,Testimonial>().ReverseMap();
        }
    }
}
