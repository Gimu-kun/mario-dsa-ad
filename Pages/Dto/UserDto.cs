namespace mario_dsa_admin.Pages.Dto;

public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int Exp { get; set; }
    public string BadgeId { get; set; } = string.Empty;
}