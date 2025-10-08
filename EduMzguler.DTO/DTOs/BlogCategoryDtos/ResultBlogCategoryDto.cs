using EduMzguler.DTO.DTOs.BlogDtos;
using EduMzguler.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduMzguler.DTO.DTOs.BlogCategoryDto
{
    public class ResultBlogCategoryDto
    {
        public int BlogCategoryId { get; set; }
        public string Name { get; set; }
        public List<ResultBlogDto> ResultBlogDtos { get; set; }
    }

}
