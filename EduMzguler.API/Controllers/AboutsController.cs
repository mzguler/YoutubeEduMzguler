using AutoMapper;
using EduMzguler.Business.Abstract;
using EduMzguler.DTO.DTOs.AboutDtos;
using EduMzguler.Entity.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduMzguler.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutsController(IGenericService<About> _aboutService, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var values = _aboutService.TGetBlogsWithCategorys();
            return Ok(values);
            
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)

        {
            var value = _aboutService.TGetById(id);
            return Ok(value);

        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _aboutService.TDelete(id);
            return Ok("Hakkımızda Alanı Silindi");
        }

        [HttpPost]
        public IActionResult Create(CreateAboutDto createAboutDto)
        {

            var newValue = _mapper.Map<About>(createAboutDto);
            _aboutService.TCreate(newValue);
            return Ok("Yeni Hakkımızda Alanı Güncellendi");

        }
        [HttpPut]
        public IActionResult Update(UpdateAboutDto updateAboutDto)
        {
            var value =_mapper.Map<About>(updateAboutDto);
            _aboutService.TUpdate(value);
            return Ok("Yeni Hakkımızda Alanı Güncellendi");

        }

    }
}
