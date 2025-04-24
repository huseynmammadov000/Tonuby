using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.CommonDTOs;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.Entities;
using TonubyExcellApp.Models.Enums;

namespace TonubyExcellApp.Services.CustomerServices;

public class CustomerService : ICustomerService
{
	private readonly IMapper _mapper;
	private readonly AppDbContext _context;

	public CustomerService(IMapper mapper, AppDbContext context)
	{
		_mapper = mapper;
		_context = context;
	}

	public async Task<List<ReferanceDto>> GetAllReferanceAsync()
	{
		var referances = await _context.Referances.ToListAsync();
		return _mapper.Map<List<ReferanceDto>>(referances);
	}

	public async Task<List<SearchResponse>> Search(string? searchTerm)
	{
		var query = _context.Customers.AsQueryable();

		if (!string.IsNullOrWhiteSpace((searchTerm)))
		{
			query = query.Where(c => c.FullName.Contains(searchTerm));
		}

		var customers = await query
			.OrderBy(c => c.CompanyName)
			.Take(5)
			.ToListAsync();

		var customerDtos = customers.Select(u => new SearchResponse
		{
			Value = u.Id,
			Label = u.CompanyName
		}).ToList();

		return customerDtos;
	}
	public async Task<CustomerDto> CreateCustomerAsync(CustomerDto customerDto)
	{
		var customer = _mapper.Map<Customer>(customerDto);
		customer.Id = Guid.NewGuid().ToString();

		var referance = await GetOrAddReferance(customerDto.ReferanceName);

		customer.ReferanceId = referance.Id;
		customer.CreatedTime = DateTime.Now;

		await _context.Customers.AddAsync(customer);
		await _context.SaveChangesAsync();

		return _mapper.Map<CustomerDto>(customer);
	}

	private async Task<Referance> GetOrAddReferance(string referanceName)
	{
		var referance = await _context.Referances
			.FirstOrDefaultAsync(r => r.ReferanceName == referanceName);

		if (referance == null)
		{
			referance = new Referance
			{
				Id = Guid.NewGuid().ToString(),
				ReferanceName = referanceName
			};

			await _context.Referances.AddAsync(referance);
			await _context.SaveChangesAsync();
		}
		return referance;
	}

	public async Task<PaginatedListDto<CustomerDto>> GetAllCustomersPaginationAsync(PaginationRequest paginationRequest)
	{
		var query = _context.Customers
			.Include(c => c.Referance)
			.OrderByDescending(c => c.CreatedTime)
			.AsQueryable();

		var totalItems = await query.CountAsync();

		var customers = await query
		.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
		.Take(paginationRequest.PageSize)
		.ToListAsync();



		var customerDtos = _mapper.Map<List<CustomerDto>>(customers);


		var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalItems);

		return new PaginatedListDto<CustomerDto>(customerDtos, paginationMeta);
	}

	public async Task<List<CustomerDto>> GetAllCustomersAsync()
	{
		var customers = await _context.Customers.ToListAsync();

		return _mapper.Map<List<CustomerDto>>(customers);
	}
	public async Task<CustomerDto> GetCustomerByIdAsync(string id)
	{
		var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
		if (customer == null) return null;

		return _mapper.Map<CustomerDto>(customer);
	}

	public async Task<CustomerDto> UpdateCustomerAsync(string id, CustomerDto customerDto)
	{
		var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
		if (customer == null) throw new ArgumentException($"Customer with ID {id} not found.");

		_mapper.Map(customerDto, customer);
		customer.Id = id;
		var referance = await GetOrAddReferance(customerDto.ReferanceName);

		customer.ReferanceId = referance.Id;
		_context.Customers.Update(customer);
		await _context.SaveChangesAsync();

		return _mapper.Map<CustomerDto>(customer);
	}

	public async Task<bool> DeleteCustomerAsync(string id)
	{
		using var transaction = await _context.Database.BeginTransactionAsync();
		try
		{

			var customer = await _context.Customers
				.Include(c => c.Checkouts) 
				.FirstOrDefaultAsync(c => c.Id == id);

			if (customer == null) return false;

			
			var checkouts = customer.Checkouts.ToList();

			if (checkouts.Any())
			{
				var companyCheckouts = checkouts
				.GroupBy(c => c.CompanyId) 
				.ToDictionary(
					g => g.Key,
					g => new
					{
						TotalGain = (double)g.Sum(c => c.Gain),
						TotalExpense = (double)g.Sum(c => c.Expense)
					}
				);

				
				var companyIds = companyCheckouts.Keys.ToList();
				var companies = await _context.Companies
					.Where(c => companyIds.Contains(c.Id))
					.ToListAsync();

				foreach (var company in companies)
				{
					if (companyCheckouts.TryGetValue(company.Id, out var companyData))
					{
						company.TotalIncome -= companyData.TotalGain;
						company.TotalExpense -= companyData.TotalExpense;
						company.TotalBalance = company.TotalIncome - company.TotalExpense;
						_context.Companies.Update(company);
					}
				}

			
				var groupedCheckouts = checkouts.GroupBy(c => new { c.DateTime, c.PersonalCompanyCategoryId });

				foreach (var group in groupedCheckouts)
				{
					var checkoutList = group.ToList();
					var date = group.Key.DateTime;
					var categoryId = group.Key.PersonalCompanyCategoryId;

					var dailySale = await _context.DailySales
						.AsNoTracking()
						.FirstOrDefaultAsync(ds =>
							ds.Date == date &&
							ds.PersonalCompanyCategoryId == categoryId);

					if (dailySale != null)
					{
						
						dailySale.TotalGain -= (double)checkoutList.Sum(c => c.Gain);
						dailySale.TotalExpense -= (double)checkoutList.Sum(c => c.Expense);
						dailySale.SalesCount -= checkoutList.Count;

						
						if (dailySale.SalesCount <= 0)
						{
							_context.DailySales.Remove(dailySale);
						}
						else
						{
							_context.DailySales.Update(dailySale);
						}
					}
				}

				
				_context.Checkouts.RemoveRange(checkouts);
			}

			var debtTransactions = await _context.Transactions.AsNoTracking()
			.Where(c => c.CustomerId == id)
			.ToListAsync();

			_context.Transactions.RemoveRange(debtTransactions);

			var meetings = await _context.Meetings
				.Where(m => m.CustomerId == id)
				.ToListAsync();
			_context.Meetings.RemoveRange(meetings);

			
			_context.Customers.Remove(customer);

			
			await _context.SaveChangesAsync();
			await transaction.CommitAsync();

			return true;
		}
		catch (Exception ex)
		{
			await transaction.RollbackAsync();
			throw new Exception("Error deleting customer: " + ex.Message);
		}
	}



	public async Task<PaginatedListDto<CustomerDto>> GetAllCustomersByReferancePaginationAsync(
		PaginationRequest paginationRequest,
		string referanceName = null,
		string status = "all",
		string search = "all")
	{
		var query = _context.Customers
			.OrderByDescending(c => c.CreatedTime)
			.Include(c => c.Referance)
			.AsQueryable();

		if (!string.IsNullOrEmpty(referanceName) && referanceName != "all")
		{
			query = query.Where(c => c.Referance != null && c.Referance.ReferanceName == referanceName);
		}

		if (!string.IsNullOrEmpty(status) && status != "all")
		{
			if (Enum.TryParse<EnumStatus>(status, out var enumStatus))
			{
				query = query.Where(c => c.Status == enumStatus);
			}
			else
			{
				throw new ArgumentException("Invalid status value");
			}
		}

		if (search != "all")
		{
			if (!string.IsNullOrEmpty(search))
			{
				search = search.ToLower();
				query = query.Where(c =>
					c.FullName.ToLower().Contains(search) ||
					c.Profession.ToLower().Contains(search) ||
					c.CompanyName.ToLower().Contains(search));
			}
		}

		var totalItems = await query.CountAsync();

		var customers = await query
			.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
			.Take(paginationRequest.PageSize)
			.ToListAsync();

		var customerDtos = _mapper.Map<List<CustomerDto>>(customers);

		var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalItems);

		return new PaginatedListDto<CustomerDto>(customerDtos, paginationMeta);
	}

	public async Task<List<CustomerDto>> GetAllDebtorCustomersAsync(string companyId)
	{
		var customersWithTransactions = await _context.Transactions
			.Where(t => t.CompanyId == companyId && t.CustomerId != null)
			.Select(t => t.Customer)
			.Distinct()
			.ToListAsync();

		return _mapper.Map<List<CustomerDto>>(customersWithTransactions);
	}


}
