namespace TonubyExcellApp.Models.DTOs.MeetingDtos;

public class MeetingAddRequest
{
    public string Name { get; set; } = null!;
    public string CompanyName { get; set; } = string.Empty!;
    public string? Description { get; set; }
    public string? CustomerId { get; set; }
    public DateTime Date { get; set; }
}