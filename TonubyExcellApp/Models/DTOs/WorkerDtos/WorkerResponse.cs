using TonubyExcellApp.Models.Enums;

namespace WebonlyAdminPanel.Models.DTOs.WorkerDtos;

public class WorkerResponse
{
    public string Id { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? Username { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public Role Role { get; set; }
}