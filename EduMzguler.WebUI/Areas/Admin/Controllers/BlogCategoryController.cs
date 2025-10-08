using EduMzguler.WebUI.DTOs.BannerDtos;
using EduMzguler.WebUI.DTOs.BlogCategoryDtos;
using EduMzguler.WebUI.Helpers;
using EduMzguler.WebUI.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;


namespace EduMzguler.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("[area]/[controller]/[action]/{id?}")]
    public class BlogCategoryController : Controller
    {
        private readonly HttpClient _client = HttpClientInstance.CreateClient();
        public async Task<IActionResult> Index()
        {
            var values = await _client.GetFromJsonAsync<List<ResultBlogCategoryDto>>("BlogCategorys");
            return View(values);
        }
        public async Task<IActionResult> DeleteBlogCategory(int id)
        {

            await _client.DeleteAsync($"BlogCategorys/{id}");
            return RedirectToAction(nameof(Index));
        }
        public IActionResult CreateBlogCategory()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CreateBlogCategory(CreateBlogCategoryDto createBlogCategoryDto)
        {
            var validator = new BlogCategoryValidator();
            var result= await validator.ValidateAsync(createBlogCategoryDto);
            if (!result.IsValid) 
            {
                ModelState.Clear();
                foreach (var x in result.Errors)
                {
                    ModelState.AddModelError(x.PropertyName,x.ErrorMessage);
                }
                return View(result);
            }
            await _client.PostAsJsonAsync("BlogCategorys", createBlogCategoryDto);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> UpdateBlogCategory(int id)
        {

            var values = await _client.GetFromJsonAsync<UpdateBlogCategoryDto>($"BlogCategorys/{id}");
            return View(values);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateBlogCategory(UpdateBlogCategoryDto updateBlogCategoryDto)
        {

            await _client.PutAsJsonAsync("BlogCategorys", updateBlogCategoryDto);
            return RedirectToAction(nameof(Index));

        }
    }
}
