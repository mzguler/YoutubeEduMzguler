using AutoMapper;
using EduMzguler.Business.Abstract;
using EduMzguler.DTO.DTOs.AboutDtos;
using EduMzguler.DTO.DTOs.MessageDtos;
using EduMzguler.Entity.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduMzguler.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController(IGenericService<Message> _messageService,IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var values = _messageService.TGetBlogsWithCategorys();
            return Ok(values);

        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)

        {
            var value = _messageService.TGetById(id);
            return Ok(value);

        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _messageService.TDelete(id);
            return Ok("Mesaj Alanı Silindi");
        }

        [HttpPost]
        public IActionResult Create(CreateMessageDto createMessageDto)
        {

            var newValue = _mapper.Map<Message>(createMessageDto);
            _messageService.TCreate(newValue);
            return Ok("Yeni Mesaj Alanı Güncellendi");

        }
        [HttpPut]
        public IActionResult Update(UpdateMessageDto updateMessageDto)
        {
            var value = _mapper.Map<Message>(updateMessageDto);
            _messageService.TUpdate(value);
            return Ok("Yeni Mesaj Alanı Güncellendi");

        }
    }
    
}
