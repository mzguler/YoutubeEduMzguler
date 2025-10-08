using AutoMapper;
using EduMzguler.Business.Abstract;
using EduMzguler.DTO.DTOs.AboutDtos;
using EduMzguler.DTO.DTOs.BannerDtos;
using EduMzguler.Entity.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduMzguler.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BannersController(IGenericService<Banner> _bannerService, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var values = _bannerService.TGetBlogsWithCategorys();
            return Ok(values);

        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)

        {
            var value = _bannerService.TGetById(id);
            return Ok(value);

        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _bannerService.TDelete(id);
            return Ok("Banner Alanı Silindi");
        }

        [HttpPost]
        public IActionResult Create(CreateBannerDto createBannerDto)
        {

            var newValue = _mapper.Map<Banner>(createBannerDto);
            _bannerService.TCreate(newValue);
            return Ok("Yeni Banner Alanı Güncellendi");

        }
        [HttpPut]
        public IActionResult Update(UpdateBannerDto updateBannerDto)
        {
            var value = _mapper.Map<Banner>(updateBannerDto);
            _bannerService.TUpdate(value);
            return Ok("Yeni Banner Alanı Güncellendi");
        }

    }
}
