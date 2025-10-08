using AutoMapper;
using EduMzguler.DTO.DTOs.SubscriberDtos;
using EduMzguler.Entity.Entities;

namespace EduMzguler.API.Mapping
{
    public class SubscriberMapping:Profile
    {
        public SubscriberMapping()
        {
            CreateMap<CreateSubscriberDto,Subscriber>().ReverseMap();
            CreateMap<UpdateSubscriberDto,Subscriber>().ReverseMap();
        }
    }
}
