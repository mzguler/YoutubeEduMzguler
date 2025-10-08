using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduMzguler.WebUI.DTOs.CourseDtos
{
    public class CreateCourseDto
    {
    
        public string CourseName { get; set; }
        public string ImageUrl { get; set; }
        public int ResultCourseCategoryId { get; set; }
        
        public decimal Price { get; set; }
        public bool IsShown { get; set; }
    }
}
