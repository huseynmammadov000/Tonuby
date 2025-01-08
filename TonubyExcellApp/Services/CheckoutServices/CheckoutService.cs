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

		var (customer, company) = await GetOrAddCustomerAsync(requestDto);
		checkout.CustomerId = customer.Id;
		checkout.CustomerNumber = customer.PhoneNumber;
		checkout.Customer = customer;

		var (product, category, categoryCompany) = await GetOrAddProductAsync(requestDto.ProductName, requestDto.CategoryName, requestDto);
		checkout.ProductId = product.Id;

		// Eğer CategoryCompany zaten şirketin bir parçasıysa tekrar eklenmeye çalışılmaz
		if (!company.CategoryCompanies.Any(cc => cc.Id == categoryCompany.Id))
		{
			company.CategoryCompanies.Add(categoryCompany);
			categoryCompany.CompanyId = company.Id;
		}

		// Eğer Customer zaten şirkete bağlıysa tekrar eklenmeye çalışılmaz
		if (!company.Customers.Any(c => c.Id == customer.Id))
		{
			company.Customers.Add(customer);
		}

		// Günlük satışları güncelle
		//var currentDate = DateTime.UtcNow;
		//var dailySale = categoryCompany.DailySales.FirstOrDefault(ds =>
		//	ds.Year == currentDate.Year &&
		//	ds.Month == currentDate.Month &&
		//	ds.Day == currentDate.Day);

		//if (dailySale != null)
		//{
		//	dailySale.SalesCount += 1; // Mevcut günün satış sayısını artır
		//}
		//else
		//{
		//	dailySale = new DailySales
		//	{
		//		Year = currentDate.Year,
		//		Month = currentDate.Month,
		//		Day = currentDate.Day,
		//		SalesCount = 1,
		//		CategoryCompanyId = categoryCompany.Id
		//	};
		//	categoryCompany.DailySales.Add(dailySale); // Yeni bir günlük satış kaydı ekle
		//}

		checkout.Id = Guid.NewGuid().ToString();
		
		if (_context.Entry(company).State == EntityState.Detached)
		{
			_context.Companies.Attach(company);
		}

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

	//public async Task<CheckoutRequestDto> UpdateCheckoutAsync(string id, CheckoutRequestDto requestDto)
	//{
	//	var checkout = await _context.Checkouts
	//		.FirstOrDefaultAsync(c => c.Id == id);

	//	if (checkout == null)
	//		throw new ArgumentException($"Checkout with ID {id} not found.");

	//	_mapper.Map(requestDto, checkout);

	//	var (customer,company) = await GetOrAddCustomerAsync(requestDto);
	//	checkout.CustomerId = customer.Id;
	//	checkout.CustomerNumber = customer.PhoneNumber;
	//	checkout.Customer = customer;


	//	var (product,category,categoryCompany) = await GetOrAddProductAsync(requestDto.ProductName, requestDto.CategoryName);
	//	checkout.ProductId = product.Id;

	//	_context.Checkouts.Update(checkout);
	//	await _context.SaveChangesAsync();

	//	return _mapper.Map<CheckoutRequestDto>(checkout);
	//}

	public async Task<CheckoutRequestDto> UpdateCheckoutAsync(string id, CheckoutRequestDto requestDto)
	{
		var checkout = await _context.Checkouts
			.Include(c => c.Product)
			.ThenInclude(p => p.Category)
			.FirstOrDefaultAsync(c => c.Id == id);

		if (checkout == null)
			throw new ArgumentException($"Checkout with ID {id} not found.");

		var oldProduct = checkout.Product;
		var oldCategoryCompany = await _context.CategoryCompanies
			.FirstOrDefaultAsync(cc => cc.CategoryCompanyName == oldProduct.Category.CategoryName);

		if (oldCategoryCompany != null)
		{
			oldCategoryCompany.CategoryGain -= checkout.Gain ?? 0;
			oldCategoryCompany.CategoryExpense -= checkout.Expense ?? 0;

			_context.CategoryCompanies.Update(oldCategoryCompany);
		}

		_mapper.Map(requestDto, checkout);

		var (customer, company) = await GetOrAddCustomerAsync(requestDto);
		checkout.CustomerId = customer.Id;
		checkout.CustomerNumber = customer.PhoneNumber;
		checkout.Customer = customer;

		var (newProduct, newCategory, newCategoryCompany) = await GetOrAddProductAsync(requestDto.ProductName, requestDto.CategoryName,requestDto);
		checkout.ProductId = newProduct.Id;

		if (newCategoryCompany != null)
		{
			newCategoryCompany.CategoryGain += requestDto.Gain ?? 0;
			newCategoryCompany.CategoryExpense += requestDto.Expense ?? 0;

			_context.CategoryCompanies.Update(newCategoryCompany);
		}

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

	private async Task<(Customer,Company)> GetOrAddCustomerAsync(CheckoutRequestDto requestDto)
	{
		var company = await _context.Companies.FirstOrDefaultAsync(cmp => cmp.CompanyName == requestDto.CompanyName);
		var customer = await _context.Customers
		.FirstOrDefaultAsync(c => c.FullName == requestDto.CustomerName && c.PhoneNumber == requestDto.CustomerNumber);
		if (company == null)
		{
			company = new Company
			{
				Id = Guid.NewGuid().ToString(),
				CompanyName = requestDto.CompanyName,


			};
			await _context.Companies.AddAsync(company);
			await _context.SaveChangesAsync();
		}
		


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

		return (customer,company);
	}



	private async Task<(Product,Category,CategoryCompany)> GetOrAddProductAsync(string productName, string categoryName,CheckoutRequestDto requestDto)
	{
		var category = await GetOrAddCategoryAsync(categoryName);
		var categoryCompany = await GetOrAddCategoryCompanyAsync(categoryName,requestDto);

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

		return (product,category,categoryCompany);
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

	private async Task<CategoryCompany> GetOrAddCategoryCompanyAsync(string categoryName, CheckoutRequestDto requestDto)
	{
		var categoryCompany = await _context.CategoryCompanies
			.Include(c => c.Company)
			.Include(c => c.DailySales) // DailySales'i dahil et
			.FirstOrDefaultAsync(c => c.CategoryCompanyName == categoryName);

		if (categoryCompany == null)
		{
			// Yeni bir CategoryCompany oluşturuluyor
			categoryCompany = new CategoryCompany
			{
				Id = Guid.NewGuid().ToString(),
				CategoryCompanyName = categoryName,
				CategoryGain = requestDto.Gain ?? 0,
				CategoryExpense = requestDto.Expense ?? 0,
				DailySales = new List<DailySales>() // DailySales'i başlat
			};

			await _context.CategoryCompanies.AddAsync(categoryCompany);
			await _context.SaveChangesAsync();
		}
		else
		{
			// Mevcut CategoryCompany'yi güncelle
			categoryCompany.CategoryGain += requestDto.Gain ?? 0;
			categoryCompany.CategoryExpense += requestDto.Expense ?? 0;
		}

		// Günlük satışları güncelle
		//var currentDate = DateTime.UtcNow;
		var dailySale = categoryCompany.DailySales.FirstOrDefault(ds =>
			ds.Year == requestDto.DateTime.Value.Year &&
			ds.Month == requestDto.DateTime.Value.Month &&
			ds.Day == requestDto.DateTime.Value.Day);

		if (dailySale != null)
		{
			dailySale.SalesCount += 1; // Mevcut günün satış sayısını artır
		}
		else
		{
			// Günlük satış kaydı oluştur
			dailySale = new DailySales
			{
				Year = requestDto.DateTime.Value.Year,
				Month = requestDto.DateTime.Value.Month,
				Day = requestDto.DateTime.Value.Day,
				SalesCount = 1,
				CategoryCompanyId = categoryCompany.Id
			};
			categoryCompany.DailySales.Add(dailySale);
			_context.DailySales.Add(dailySale);
			await _context.SaveChangesAsync();
		}

		return categoryCompany;
	}



}
