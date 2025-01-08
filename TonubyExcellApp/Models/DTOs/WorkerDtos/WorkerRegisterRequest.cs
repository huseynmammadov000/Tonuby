using TonubyExcellApp.Models.Enums;

namespace TonubyExcellApp.Models.DTOs.WorkerDtos;

public class WorkerRegisterRequest
{
    public string FullName { get; set; } = null!;
    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;
    public Role Role { get; set; }
}