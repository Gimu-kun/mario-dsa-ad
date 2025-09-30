using System.Text.Json;
using mario_dsa_admin.Pages.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace mario_dsa_admin.Pages.Challenge;

public class ChallengeModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<ChallengeModel> _logger;

    [BindProperty(SupportsGet = true)] 
    public string? Difficulty { get; set; }
    [BindProperty(SupportsGet = true)] 
    public string? Id { get; set; }
    public List<ChallengeListDto> Challenges { get; set; } = new();

    public ChallengeModel(IHttpClientFactory clientFactory, ILogger<ChallengeModel> logger)
    {
        _clientFactory = clientFactory;
        _logger = logger;
    }
    
    public async Task OnGetAsync()
    {
        var client = _clientFactory.CreateClient();
        var response = await client.GetAsync("http://localhost:5119/api/challenge/get-all" +
                                             (string.IsNullOrEmpty(Difficulty) ? "" : $"?difficulty={Difficulty}") +
                                             (string.IsNullOrEmpty(Id) ? "" : $"&id={Id}"));
        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var parsed = JsonSerializer.Deserialize<List<ChallengeListDto>>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            Challenges = parsed ?? new List<ChallengeListDto>();
        }
        else
        {
            Challenges = new List<ChallengeListDto>();
        }
    }
}

public class ChallengeListDto
{
    public string Id { get; set; }
    public string Difficulty { get; set; }
    public int MaxCapacity { get; set; }
    public int MaxValue { get; set; }
    public int MaxDuration { get; set; }
    public DateTime CreatedAt { get; set; }
    
}
