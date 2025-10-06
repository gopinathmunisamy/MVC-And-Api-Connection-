using LaborsMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace LaborsMVC.Controllers
{
    public class LaborsController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;

        public LaborsController(IConfiguration configuration)
        {
            _httpClient = new HttpClient();
            _apiBaseUrl = configuration.GetValue<string>("ApiBaseUrls:LaborsApi"); // Get from appsettings.json
        }

        // GET: Labors
        public async Task<IActionResult> Index()
        {
            List<Labor> labors = new List<Labor>();
            HttpResponseMessage response = await _httpClient.GetAsync(_apiBaseUrl + "api/Labors");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                labors = JsonConvert.DeserializeObject<List<Labor>>(data);
            }
            return View(labors);
        }

        // GET: Labors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Labors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Labor labor)
        {
            if (ModelState.IsValid)
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(labor), Encoding.UTF8, "application/json");
                HttpResponseMessage response = await _httpClient.PostAsync(_apiBaseUrl + "api/Labors", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
            }
            return View(labor);
        }

        // GET: Labors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Labor labor = null;
            HttpResponseMessage response = await _httpClient.GetAsync(_apiBaseUrl + $"api/Labors/{id}");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                labor = JsonConvert.DeserializeObject<Labor>(data);
            }

            if (labor == null)
            {
                return NotFound();
            }
            return View(labor);
        }

        // POST: Labors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Labor labor)
        {
            if (id != labor.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(labor), Encoding.UTF8, "application/json");
                HttpResponseMessage response = await _httpClient.PutAsync(_apiBaseUrl + $"api/Labors/{id}", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
            }
            return View(labor);
        }

        // GET: Labors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Labor labor = null;
            HttpResponseMessage response = await _httpClient.GetAsync(_apiBaseUrl + $"api/Labors/{id}");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                labor = JsonConvert.DeserializeObject<Labor>(data);
            }

            if (labor == null)
            {
                return NotFound();
            }
            return View(labor);
        }

        // POST: Labors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            HttpResponseMessage response = await _httpClient.DeleteAsync(_apiBaseUrl + $"api/Labors/{id}");

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
            return View();
        }
    }
}