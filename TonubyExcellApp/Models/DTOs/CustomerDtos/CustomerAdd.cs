namespace WebonlyAdminPanel.Models.DTOs.CustomerDtos;

public class CustomerAdd
{
    public string Fullname { get; set; } = null!;
    public string? Company { get; set; }
    public List<string>? Phones { get; set; }
    public string? Description { get; set; }
    public List<string>? Emails { get; set; }
    public List<string>? Links { get; set; }
}