using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace mario_dsa_admin.Pages.DashBoard
{
    public class DashBoardModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public GeneralAnalyzingDto generalAnalyzings { get; set; }

        public DashBoardModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task OnGetAsync()
        {
            var client = _clientFactory.CreateClient();

            var response = await client.GetAsync("http://localhost:5119/api/Analyzing/General");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();

                // Deserialize JSON về DTO
                var parsed = JsonSerializer.Deserialize<GeneralAnalyzingDto>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                generalAnalyzings = parsed ?? new GeneralAnalyzingDto();
            }
            else
            {
                generalAnalyzings = new GeneralAnalyzingDto();
            }
        }
    }
}