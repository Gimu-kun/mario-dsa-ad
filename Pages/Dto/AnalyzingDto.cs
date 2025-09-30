public class ChallengeAnalyzingDto
{
    public Guid ChallengeId { get; set; }
    public string Difficulty { get; set; }
    public double AvarageScore { get; set; }
    public double AvarageTime { get; set; }
    public int GameCount { get; set; }
}

public class GeneralAnalyzingDto
{
    public int UserCount { get; set; }
    public int EasyChallengeCount { get; set; }
    public int MediumChallengeCount { get; set; }
    public int HardChallengeCount { get; set; }
    public int SignleGameCount { get; set; }
    public int MultipleGameCount { get; set; }
    public List<ChallengeAnalyzingDto> ChallengesAnalyzings { get; set; } = new();

    // Thêm để vẽ biểu đồ bar
    public Dictionary<string, int> GamesPerDay { get; set; } = new();
}