using TonubyExcellApp.Models.Enums;

namespace TonubyExcellApp.Models.DTOs.MeetingDtos;

public class MeetingResponse
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CompanyName {  get; set; } = string.Empty;    
    public Status Status { get; set; }
    public DateTime Date { get; set; }
}