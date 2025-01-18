using TonubyExcellApp.Models.Enums;

namespace TonubyExcellApp.Models.DTOs.MeetingDtos;

public class MeetingUpdate
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string CompanyName { get; set; } = null!;
    public string? Description { get; set; }
    public string? CustomerId { get; set; }
    public DateTime Date { get; set; }
    public Status Status { get; set; }
}