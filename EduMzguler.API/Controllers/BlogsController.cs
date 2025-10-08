using AutoMapper;
using EduMzguler.Business.Abstract;
using EduMzguler.DTO.DTOs.AboutDtos;
using EduMzguler.DTO.DTOs.BannerDtos;
using EduMzguler.DTO.DTOs.BlogDtos;
using EduMzguler.Entity.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduMzguler.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogsController(IMapper _mapper, IBlogService _blogservice) : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var values = _blogservice.TGetBlogsWithCategories();
            return Ok(values);

        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)

        {
            var value = _blogservice.TGetById(id);
            return Ok(value);

        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _blogservice.TDelete(id);
            return Ok("Hakkımızda Alanı Silindi");
        }

        [HttpPost]
        public IActionResult Create(CreateBlogDto createBlogDto)
        {

            var newValue = _mapper.Map<Blog>(createBlogDto);
            _blogservice.TCreate(newValue);
            return Ok("Yeni Blog Alanı Güncellendi");

        }
        [HttpPut]
        public IActionResult Update(UpdateBlogDto updateBlogDto)
        {
            var value = _mapper.Map<Blog>(updateBlogDto);
            _blogservice.TUpdate(value);
            return Ok("Yeni Blog Alanı Güncellendi");
        }

    }
}
