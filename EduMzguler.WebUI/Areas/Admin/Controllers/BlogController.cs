using EduMzguler.WebUI.DTOs.BlogCategoryDtos;
using EduMzguler.WebUI.DTOs.BlogDtos;
using EduMzguler.WebUI.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EduMzguler.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("[area]/[controller]/[action]/{id?}")]
    public class BlogController : Controller
    {
        private readonly HttpClient _client = HttpClientInstance.CreateClient();
        public async Task CategoryDropdown()
        {
            var categoryList = await _client.GetFromJsonAsync<List<ResultBlogCategoryDto>>("BlogCategorys");
            List<SelectListItem> BlogCategorys =(from x in categoryList
                                                 select new SelectListItem
                                                 {
                                                     Text =x.Name,
                                                     Value= x.BlogCategoryId.ToString()
                                                 }).ToList();
            ViewBag.categories = BlogCategorys;
        }
        public async Task<IActionResult> Index()
        {

            var values = await _client.GetFromJsonAsync<List<ResultBlogDto>>("blogs");
            return View(values);
        }

        public async Task<IActionResult> DeleteBlog(int id)
        {  

            await _client.DeleteAsync($"blogs/{id}");
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public  async Task<IActionResult> CreateBlog()
        {
            await CategoryDropdown();
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CreateBlog(CreateBlogDto createblogDto)
        {

            await _client.PostAsJsonAsync("blogs", createblogDto);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateBlog(int id)
        {
            await CategoryDropdown();
            var value = await _client.GetFromJsonAsync<UpdateBlogDto>("blogs/" +id);
            return View(value);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateBlog(UpdateBlogDto updateblogDto)
        {

            await _client.PutAsJsonAsync("blogs", updateblogDto);
            return RedirectToAction("Index");

        }
    }
}