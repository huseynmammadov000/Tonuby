using TonubyExcellApp.Models.Enums;

namespace TonubyExcellApp.Models.DTOs.WorkerDtos;

public class WorkerDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Role Role { get; set; }
}
