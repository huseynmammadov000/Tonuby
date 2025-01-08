using TonubyExcellApp.Models.Enums;

namespace TonubyExcellApp.Models.DTOs.WorkerDtos;

public class WorkerUpdate
{
    public string Id { get; set; } = null!;
    public Role Role { get; set; }
    public string Fullname { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string? Password { get; set; }
}