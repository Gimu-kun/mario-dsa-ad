using System.Net.Http;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;
using mario_dsa_admin.Pages.Dto;

namespace mario_dsa_admin.Pages.Users
{
    public class UsersModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public UsersModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public List<UserDto> Users { get; set; } = new();

        public async Task OnGetAsync(string? search, string? badgeId)
        {
            var client = _clientFactory.CreateClient();

            // Gắn query string
            var url = $"http://localhost:5119/api/users/get-all?search={search}&badgeId={badgeId}";
            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                var users = JsonSerializer.Deserialize<List<UserDto>>(json, options);

                if (users != null)
                {
                    Users = users;
                }
            }
        }
    }
}