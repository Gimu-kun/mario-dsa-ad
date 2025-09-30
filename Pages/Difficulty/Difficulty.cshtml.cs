using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace mario_dsa_admin.Pages.Difficulty
{
    public class DifficultyModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public DifficultyModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        public List<Difficulty> Difficulties { get; set; } = new();

        [BindProperty]
        public Difficulty Input { get; set; } = new();

        public async Task OnGetAsync()
        {
            var data = await _httpClient.GetFromJsonAsync<List<Difficulty>>("http://localhost:5119/api/difficulty");
            if (data != null)
                Difficulties = data;
        }

        public async Task<IActionResult> OnPostCreateAsync(Difficulty input)
        {
            if (!ModelState.IsValid) return Page();

            var response = await _httpClient.PostAsJsonAsync("http://localhost:5119/api/difficulty", input);
            if (response.IsSuccessStatusCode)
                return RedirectToPage();

            ModelState.AddModelError("", "Thêm mới thất bại");
            return Page();
        }

        public async Task<IActionResult> OnPostEditAsync(Difficulty input)
        {
            if (!ModelState.IsValid) return Page();

            var response = await _httpClient.PutAsJsonAsync($"http://localhost:5119/api/difficulty/{input.Id}", input);
            if (response.IsSuccessStatusCode)
                return RedirectToPage();

            ModelState.AddModelError("", "Cập nhật thất bại");
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/difficulty/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToPage();

            ModelState.AddModelError("", "Xoá thất bại");
            return Page();
        }
    }

    public class Difficulty
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int MinValue { get; set; }
        public int MinWeight { get; set; }

        public int ValueRange { get; set; }
        public int WeightRange { get; set; }

        public int ItemsCount { get; set; }
        public int MissCount { get; set; }
        public int MaxScore { get; set; }
        public int Duration { get; set; }

        // Computed properties
        public int MaxWeight => MinWeight + WeightRange;
        public int MaxValue => MinValue + ValueRange;
        public int MaxWeightPerItem =>
            ItemsCount > 0 ? (int)Math.Floor((double)(MinWeight + WeightRange) / ItemsCount) : 0;
    }
}
