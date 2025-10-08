using EduMzguler.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduMzguler.DTO.DTOs.CourseCategoryDto
{
    public class ResultCourseCategoryDto
    {
        public int CourseCategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
        public bool IsShown { get; set; }

        public List<Course> Courses { get; set; }
    }
}
