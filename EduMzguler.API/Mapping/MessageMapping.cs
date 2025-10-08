using AutoMapper;
using EduMzguler.DTO.DTOs.MessageDtos;
using EduMzguler.Entity.Entities;

namespace EduMzguler.API.Mapping
{
    public class MessageMapping :Profile
    {
        public MessageMapping()
        {
            CreateMap<CreateMessageDto, Message>().ReverseMap();
            CreateMap<CreateMessageDto, Message>().ReverseMap();
        }
    }
}
