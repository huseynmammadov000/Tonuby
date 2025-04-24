using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.Design;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.Entities;
using TonubyExcellApp.Services.CustomerServices;

namespace TonubyExcellApp.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class CustomerController : ControllerBase
	{
		private readonly ICustomerService _customerService;

		public CustomerController(ICustomerService customerService)
		{
			_customerService = customerService;
		}

		[HttpPost("create-customer")]
		public async Task<IActionResult> CreateCustomer([FromBody] CustomerDto customerDto)
		{
			var createdCustomer = await _customerService.CreateCustomerAsync(customerDto);
			return Ok(createdCustomer);
		}

		[HttpGet("search")]
		public async Task<IActionResult> Search([FromQuery] string? searchTerm)
		{
			try
			{
				var result = await _customerService.Search(searchTerm);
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

		[HttpGet("get-customers-pagination")]
		public async Task<ActionResult<PaginatedListDto<CustomerDto>>> GetAllCustomersPagination([FromQuery] PaginationRequest paginationRequest)
		{
			var customers = await _customerService.GetAllCustomersPaginationAsync(paginationRequest);
			return Ok(customers);
		}
		[HttpGet("get-customers")]
		public async Task<IActionResult> GetAllCustomers()
		{
			var customers = await _customerService.GetAllCustomersAsync();
			return Ok(customers);
		}

		[HttpGet("get-debtor-customers/{companyId}")]
		public async Task<IActionResult> GetAllDebtorCustomers(string companyId)
		{
			var customers = await _customerService.GetAllDebtorCustomersAsync(companyId);
			return Ok(customers);
		}

		[HttpGet("get-customer/{id}")]
		public async Task<IActionResult> GetCustomerById(string id)
		{
			var customer = await _customerService.GetCustomerByIdAsync(id);
			if (customer == null)
				return NotFound($"Customer with ID {id} not found.");
			return Ok(customer);
		}

		[HttpPut("update-customer/{id}")]
		public async Task<IActionResult> UpdateCustomer(string id, [FromBody] CustomerDto customerDto)
		{
			var updatedCustomer = await _customerService.UpdateCustomerAsync(id, customerDto);
			if (updatedCustomer == null)
				return BadRequest($"Customer with ID {id} not found.");
			return Ok(updatedCustomer);
		}

		[HttpDelete("delete-customer/{id}")]
		public async Task<IActionResult> DeleteCustomer(string id)
		{
			var result = await _customerService.DeleteCustomerAsync(id);
			if (!result)
				return NotFound($"Customer with ID {id} not found.");
			return NoContent();
		}

		[HttpGet("get-all-referances")]
		public async Task<IActionResult> GetAllReferances()
		{
			var referances = await _customerService.GetAllReferanceAsync();
			return Ok(referances);
		}

		[HttpGet("get-all-customers-by-referance")]
		public async Task<IActionResult> GetAllCustomersByReferance([FromQuery]PaginationRequest paginationRequest,[FromQuery]string referanceName, [FromQuery] string status, [FromQuery] string search)
		{
			var result = await _customerService.GetAllCustomersByReferancePaginationAsync(paginationRequest, referanceName,status,search);
			return Ok(result);
		}
	}



}
