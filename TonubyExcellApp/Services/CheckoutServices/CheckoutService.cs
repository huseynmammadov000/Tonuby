using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.Checkout;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.Entities;

public class CheckoutService : ICheckoutService
{
	private readonly IMapper _mapper;
	private readonly AppDbContext _context;

	public CheckoutService(IMapper mapper, AppDbContext context)
	{
		_mapper = mapper;
		_context = context;
	}

	public async Task<CheckoutRequestDto> CreateCheckoutAsync(CheckoutRequestDto requestDto)
	{
		var checkout = _mapper.Map<Checkout>(requestDto);

		var customer = await GetOrAddCustomerAsync(requestDto);
		checkout.CustomerId = customer.Id;
		checkout.CustomerNumber = customer.PhoneNumber;
		checkout.Customer = customer;

		var (product, category) = await GetOrAddProductAsync(requestDto.ProductName, requestDto.CategoryName);
		checkout.ProductId = product.Id;

		category.CategoryGain += checkout.Gain ?? 0;
		category.CategoryExpense += checkout.Expense ?? 0;

		if (checkout.DateTime == null)
		{
			throw new InvalidOperationException($"DateTime değeri null geldi. Gönderilen değer: {requestDto.DateTime}");
		}

		Console.WriteLine($"DateTime: {checkout.DateTime.Value}");

		int year = checkout.DateTime.Value.Year;
		int month = checkout.DateTime.Value.Month;
		int day = checkout.DateTime.Value.Day;

		var monthlySales = await _context.CategoryMonthlySales
			.FirstOrDefaultAsync(s => s.CategoryId == category.Id && s.Year == year && s.Month == month && s.Day == day);

		if (monthlySales == null)
		{
			monthlySales = new CategoryMonthlySales
			{
				CategoryId = category.Id,
				Year = year,
				Month = month,
				Day = day,
				SalesCount = 1
			};

			await _context.CategoryMonthlySales.AddAsync(monthlySales);
		}
		else
		{
			monthlySales.SalesCount += 1;
			_context.CategoryMonthlySales.Update(monthlySales);
		}

		checkout.Id = Guid.NewGuid().ToString();
		_context.Categories.Update(category);
		await _context.Checkouts.AddAsync(checkout);
		await _context.SaveChangesAsync();

		return _mapper.Map<CheckoutRequestDto>(checkout);
	}



	public async Task<PaginatedListDto<CheckoutRequestDto>> GetAllCheckoutsAsync(PaginationRequest paginationRequest)
	{
		var query = _context.Checkouts.Include(c => c.Customer)
			.Include(c => c.Product)
			.ThenInclude(p => p.Category).AsQueryable();

		var totalItems = await query.CountAsync();

		var chekouts = await query
		.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
		.Take(paginationRequest.PageSize)
		.ToListAsync();

		var checkoutDtos = _mapper.Map<List<CheckoutRequestDto>>(chekouts);


		var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalItems);

		return new PaginatedListDto<CheckoutRequestDto>(checkoutDtos, paginationMeta);

	}

	public async Task<CheckoutRequestDto> GetCheckoutByIdAsync(string id)
	{
		var checkout = await _context.Checkouts
			.Include(c => c.Customer)
			.Include(c => c.Product)
			.ThenInclude(p => p.Category)
			.FirstOrDefaultAsync(c => c.Id == id);

		if (checkout == null)
			throw new ArgumentException($"Checkout with ID {id} not found.");

		return _mapper.Map<CheckoutRequestDto>(checkout);
	}

	public async Task<CheckoutRequestDto> UpdateCheckoutAsync(string id, CheckoutRequestDto requestDto)
	{
		var checkout = await _context.Checkouts
			.FirstOrDefaultAsync(c => c.Id == id);

		if (checkout == null)
			throw new ArgumentException($"Checkout with ID {id} not found.");

		_mapper.Map(requestDto, checkout);

		var customer = await GetOrAddCustomerAsync(requestDto);
		checkout.CustomerId = customer.Id;
		checkout.CustomerNumber = customer.PhoneNumber;
		checkout.Customer = customer;


		var (product,category) = await GetOrAddProductAsync(requestDto.ProductName, requestDto.CategoryName);
		checkout.ProductId = product.Id;

		_context.Checkouts.Update(checkout);
		await _context.SaveChangesAsync();

		return _mapper.Map<CheckoutRequestDto>(checkout);
	}

	public async Task<bool> DeleteCheckoutAsync(string id)
	{
		var checkout = await _context.Checkouts.FirstOrDefaultAsync(c => c.Id == id);
		if (checkout == null)
			return false;

		_context.Checkouts.Remove(checkout);
		await _context.SaveChangesAsync();

		return true;
	}

	private async Task<Customer> GetOrAddCustomerAsync(CheckoutRequestDto requestDto)
	{
		var customer = await _context.Customers
		.FirstOrDefaultAsync(c => c.FullName == requestDto.CustomerName && c.PhoneNumber == requestDto.CustomerNumber);

		if (customer == null)
		{
			customer = new Customer
			{
				Id = Guid.NewGuid().ToString(),
				FullName = requestDto.CustomerName,
				PhoneNumber = requestDto.CustomerNumber,
				CompanyName = requestDto.CompanyName,

			};

			await _context.Customers.AddAsync(customer);
			await _context.SaveChangesAsync();
		}
		else
		{

			if (_context.Entry(customer).State == EntityState.Detached)
			{
				_context.Customers.Attach(customer);
			}
		}

		return customer;
	}

	private async Task<(Product,Category)> GetOrAddProductAsync(string productName, string categoryName)
	{
		var category = await GetOrAddCategoryAsync(categoryName);

		var product = await _context.Products
			.Include(p => p.Category)
			.FirstOrDefaultAsync(p => p.Name == productName);

		if (product == null)
		{

			product = new Product
			{
				Id = Guid.NewGuid().ToString(),
				Name = productName,
				CategoryId = category.Id,
				
			};

			await _context.Products.AddAsync(product);
			await _context.SaveChangesAsync();
		}

		if (product.CategoryId != category.Id)
		{

			product.CategoryId = category.Id;
			 _context.Products.Update(product);
			await _context.SaveChangesAsync();
		}

		return (product,category);
	}

	private async Task<Category> GetOrAddCategoryAsync(string categoryName)
	{
		var category = await _context.Categories
			.Include(c => c.Products)
			.FirstOrDefaultAsync(c => c.CategoryName == categoryName);

		if (category == null)
		{
			category = new Category
			{
				Id = Guid.NewGuid().ToString(),
				CategoryName = categoryName
			};

			await _context.Categories.AddAsync(category);
			await _context.SaveChangesAsync();
		}
		return category;
	}
}
