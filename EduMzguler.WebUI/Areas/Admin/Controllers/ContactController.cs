using EduMzguler.WebUI.DTOs.ContactDtos;
using EduMzguler.WebUI.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace EduMzguler.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("[area]/[controller]/[action]/{id?}")]
    public class ContactController : Controller
    {
        private readonly HttpClient _client = HttpClientInstance.CreateClient();
        public async Task<IActionResult> Index()
        {

            var values = await _client.GetFromJsonAsync<List<ResultContactDto>>("contacts");
            return View(values);
        }

        public async Task<IActionResult> DeleteContact(int id)
        {

            await _client.DeleteAsync($"Contacts/{id}");
            return RedirectToAction(nameof(Index));
        }
        public IActionResult CreateContact()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CreateContact(CreateContactDto createContactDto)
        {

            await _client.PostAsJsonAsync("Contacts", createContactDto);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> UpdateContact(int id)
        {

            var values = await _client.GetFromJsonAsync<UpdateContactDto>($"Contacts/{id}");
            return View(values);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateContact(UpdateContactDto updateContactDto)
        {

            await _client.PutAsJsonAsync("Contacts", updateContactDto);
            return RedirectToAction(nameof(Index));

        }
    }
}
