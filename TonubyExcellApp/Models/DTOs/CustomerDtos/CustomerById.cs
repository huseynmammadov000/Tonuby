namespace WebonlyAdminPanel.Models.DTOs.CustomerDtos;

public class CustomerById
{
    public string Fullname { get; set; } = null!;
    public string Company { get; set; } = string.Empty;
    public List<string> Phones { get; set; } = [];
    public string Description { get; set; } = string.Empty;
    public List<string> Emails { get; set; } = [];
    public List<string> Links { get; set; } = [];
}