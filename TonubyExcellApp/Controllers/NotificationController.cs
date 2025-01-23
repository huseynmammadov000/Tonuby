using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.PushNotification;
using TonubyExcellApp.Services.PushNotificationServices;

namespace TonubyExcellApp.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class NotificationController(IPushNotificationService pushNotificationService) : ControllerBase
{
    private readonly IPushNotificationService _pushNotificationService = pushNotificationService;

    [HttpGet("all")]
    public async Task<ActionResult<PaginatedListDto<GetNotificationResponse>>> GetNotifications(PaginationRequest request)
    {
        try
        {
            var data = await _pushNotificationService.GetNotifications(request);

            return Ok(data);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);

        }
    }


    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe([FromBody] SubscribeRequest request)
    {
        try
        {

            var result = await _pushNotificationService.Subscribe(request);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);

        }
    }

}