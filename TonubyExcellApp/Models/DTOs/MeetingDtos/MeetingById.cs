using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.WorkerDtos;
using TonubyExcellApp.Models.Enums;

namespace TonubyExcellApp.Models.DTOs.MeetingDtos;

public class MeetingById
{
    public string Name { get; set; } = string.Empty;
    public CustomerResponse? Customer { get; set; }
    public string CompanyName {  get; set; } = string.Empty;    
    public WorkerDto Worker { get; set; } = null!;
    public DateTime Date { get; set; }
    public Status Status { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
}