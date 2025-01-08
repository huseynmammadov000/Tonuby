namespace WebonlyAdminPanel.Models.DTOs.CustomerDtos;

public class CustomerResponse
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<string> Emails { get; set; } = [];
    public List<string> Phones { get; set; } = [];
}