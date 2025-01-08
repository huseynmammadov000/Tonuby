using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Services.MeetingServices;
using TonubyExcellApp.Models.DTOs.MeetingDtos;

namespace TonubyExcellApp.Controllers;

[Route("api/[controller]")]
[ApiController]
//[Authorize]
public class MeetingController(IMeetingService service) : ControllerBase
{
	private readonly IMeetingService _service = service;

	[HttpGet("all")]
	public async Task<ActionResult<PaginatedListDto<MeetingResponse>>> All([FromQuery] PaginationRequest request)
	{
		try
		{
			var result = await _service.All(request);

			return Ok(result);
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpGet("{id}")]
	public async Task<ActionResult<List<MeetingResponse>>> GetById([FromRoute] string id)
	{
		try
		{
			var result = await _service.GetById(id);
			return Ok(result);
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpGet("getbydate/{date}")]
	public async Task<ActionResult<List<MeetingResponse>>> GetByDate([FromRoute] DateTime date)
	{
		try
		{
			var result = await _service.GetByDate(date);
			return Ok(result);
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPost("add")]
	public async Task<IActionResult> Add([FromBody] MeetingAddRequest request)
	{
		try
		{
			var result = await _service.Add(request);
			return Ok(result);
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPost("update")]
	public async Task<IActionResult> Update([FromBody] MeetingUpdate request)
	{
		try
		{
			await _service.Update(request);
			return Ok();
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpDelete("{Id}")]
	public async Task<IActionResult> Delete([FromRoute] string Id)
	{
		try
		{
			await _service.Delete(Id);
			return Ok();
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPost("set-finish")]
	public async Task<IActionResult> SetFinish([FromBody] StatusRequest request)
	{
		try
		{
			await _service.SetFinished(request);
			return Ok();
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpPost("set-cancel")]
	public async Task<IActionResult> SetCancel([FromBody] StatusRequest request)
	{
		try
		{
			await _service.SetCanceled(request);
			return Ok();
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}

	[HttpGet("get-dates")]
	public async Task<ActionResult<GetDate>> GetDates([FromQuery] int month)
	{
		try
		{
			var result = await _service.GetDates(month);
			return Ok(result);
		}
		catch (InvalidOperationException ex)
		{
			return BadRequest(ex.Message);
		}
		catch (Exception ex)
		{
			return BadRequest(ex.Message);
		}
	}
}