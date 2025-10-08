using AutoMapper;
using EduMzguler.DTO.DTOs.ContactDtos;
using EduMzguler.Entity.Entities;

namespace EduMzguler.API.Mapping
{
    public class ContactMapping : Profile
    {
        public ContactMapping()
        {
            CreateMap<CreateContactDto, Contact>().ReverseMap();
            CreateMap<UpdateContactDto, Contact>().ReverseMap();
        }
    }
}
