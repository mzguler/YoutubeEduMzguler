using EduMzguler.DTO.DTOs.CourseDtos;
using EduMzguler.WebUI.DTOs.CourseCategoryDtos;
using EduMzguler.WebUI.DTOs.CourseDtos;
using EduMzguler.WebUI.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduMzguler.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("[area]/[controller]/[action]/{id?}")]
    public class CourseController : Controller
    {
        private readonly HttpClient _client = HttpClientInstance.CreateClient();

        public async Task CourseCategoryDropdown()
        {
            var courseCategoryList = await _client.GetFromJsonAsync<List<ResultCourseCategoryDto>>("courseCategories");                                                         
            List<SelectListItem> courseCategories=(from x in courseCategoryList
                                                   select new  SelectListItem
                                                   {
                                                       Text = x.Name,
                                                       Value= x.CourseCategoryId.ToString()
                                                       
                                                   }).ToList();
        }
        public async Task<IActionResult> Index()
        {
            var values = await _client.GetFromJsonAsync<List<ResultCourseDto>>("Courses");
            return View(values);
        }

        public async Task<IActionResult> DeleteCourse(int id)
        {

            await _client.DeleteAsync($"Courses/{id}");
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]

        public async Task<IActionResult> CreateCourse()
        {
            await CourseCategoryDropdown();
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CreateCourse(CreateCourseDto createCourseDto)
        {

            await _client.PostAsJsonAsync("Courses", createCourseDto);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]

        public async Task<IActionResult> UpdateCourse(int id)
        {
            await CourseCategoryDropdown();
            var values = await _client.GetFromJsonAsync<UpdateCourseDto>($"Courses/{id}");
            return View(values);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateCourse(UpdateCourseDto updateCourseDto)
        {

            await _client.PutAsJsonAsync("Courses", updateCourseDto);
            return RedirectToAction(nameof(Index));

        }
    }
}
