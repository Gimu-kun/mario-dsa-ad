using System.Diagnostics;
using System.Text.Json;
using mario_dsa_admin.Pages.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace mario_dsa_admin.Pages.User
{
    public class UserDetailModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly ILogger<UserDetailModel> _logger;

        public UserDetailModel(IHttpClientFactory clientFactory,ILogger<UserDetailModel> logger)
        {
            _clientFactory = clientFactory;
            _logger = logger;
        }

        [BindProperty(SupportsGet = true)]
        public string Id { get; set; } = "";

        public UserDto? User { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public string? Mode { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? Difficulty { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }
        public List<UserHistoryDto> History { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrEmpty(Id))
                return NotFound();

            var client = _clientFactory.CreateClient();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            // API lấy người dùng
            var userResponse = await client.GetAsync($"http://localhost:5119/api/users/{Id}");
            if (!userResponse.IsSuccessStatusCode)
                return NotFound();

            var userJson = await userResponse.Content.ReadAsStringAsync();
            User = JsonSerializer.Deserialize<UserDto>(userJson, options);
            if (User == null)
                return NotFound();
            
            // API lấy lịch sử
            // 1. Xây dựng URL một lần
            var historyUrl = $"http://localhost:5119/api/take-challenge/get-all?id={Id}" +
                             (string.IsNullOrEmpty(Mode) ? "" : $"&mode={Mode}") +
                             (string.IsNullOrEmpty(Difficulty) ? "" : $"&difficulty={Difficulty}") +
                             (string.IsNullOrEmpty(Search) ? "" : $"&search={Search}");
            
            var historyResponse = await client.GetAsync(historyUrl);
            
            if (historyResponse.IsSuccessStatusCode)
            {
                var historyJson = await historyResponse.Content.ReadAsStringAsync();
                var userHistory = JsonSerializer.Deserialize<detailHistoryResDto>(historyJson, options);
                if (userHistory != null)
                {
                    History = userHistory.data;
                }
            }

            return Page();
        }
    }

    public class UserHistoryDto
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Mode { get; set; } = "";
        public string ChallengeId { get; set; } = "";
        public string ChallengeDifficulty { get; set; } = "";
        public int TakenScore { get; set; }
        public DateTime TakenAt { get; set; }
        public int MaxScore { get; set; }
        public int SpendTime { get; set; }
    }

    public class detailHistoryResDto
    {
        public string message { get; set; }
        public List<UserHistoryDto> data { get; set; }
    }
}
