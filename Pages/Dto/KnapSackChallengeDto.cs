namespace mario_dsa_admin.Pages.Dto;

public class ChallengeListDto
{
    public required string Id { get; set; }
    public int MaxCapacity { get; set; }
    public int MaxValue { get; set; }
    public int MaxDuration { get; set; }
    public string Difficulty { get; set; }
    public DateTime? CreatedAt { get; set; }
}

public class KnapSackChallengeDto : ChallengeListDto
{
    public string Topic { get; set; }
    public string QuesDataJson { get; set; }
    public string DpBoardJson { get; set; }
    public string DpBoardWithMissJson { get; set; }
    public string ResultItemsJson { get; set; }
}