using AutoMapper;
using EduMzguler.Business.Abstract;
using EduMzguler.DTO.DTOs.AboutDtos;
using EduMzguler.DTO.DTOs.CourseDtos;
using EduMzguler.Entity.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduMzguler.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController(IGenericService<Course> _courseService,IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var values = _courseService.TGetBlogsWithCategorys();
            return Ok(values);

        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)

        {
            var value = _courseService.TGetById(id);
            return Ok(value);

        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _courseService.TDelete(id);
            return Ok("Kurs Alanı Silindi");
        }

        [HttpPost]
        public IActionResult Create(CreateCourseDto createCourseDto)
        {

            var newValue = _mapper.Map<Course>(createCourseDto);
            _courseService.TCreate(newValue);
            return Ok("Yeni Kurs Alanı Güncellendi");

        }
        [HttpPut]
        public IActionResult Update(UpdateCourseDto updateCourseDto)
        {
            var value = _mapper.Map<Course>(updateCourseDto);
            _courseService.TUpdate(value);
            return Ok("Yeni Kurs Alanı Güncellendi");

        }
    }
}
