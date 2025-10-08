using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduMzguler.WebUI.DTOs.CourseCategoryDtos
{
    public class CreateCourseCategoryDto
    {
       
        public string Name { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
        public bool IsShown { get; set; }

    }
}
