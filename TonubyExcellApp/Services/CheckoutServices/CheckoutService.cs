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
		checkout.Id = Guid.NewGuid().ToString();

		var customer = await GetOrAddCustomerAsync(requestDto);
		checkout.CustomerId = customer.Id;
		await _context.Checkouts.AddAsync(checkout);
		await _context.SaveChangesAsync();

		var (product, company, personalCompanyCategory, dailySaleId) = await GetOrAddProductAndCompanyAndPersonalCompanyCategoryAsync(requestDto);


		checkout.ProductId = product.Id;
		checkout.CompanyId = company.Id;
		checkout.DailySalesId = dailySaleId;
		checkout.PersonalCompanyCategoryId = personalCompanyCategory.Id;
		checkout.CreatedTime = DateTime.Now;

		_context.Checkouts.Update(checkout);
		await _context.SaveChangesAsync();

		return _mapper.Map<CheckoutRequestDto>(checkout);
	}


	public async Task<PaginatedListDto<CheckoutRequestDto>> GetAllCheckoutsByCompanyAsync(
		string companyId,
		PaginationRequest paginationRequest,
		string customerName = null,
		string categoryName = null,
		string productName = null,
		string search = "all")
	{
		var query = _context.Checkouts
			.Include(c => c.Product)
			.ThenInclude(p => p.PersonalCompanyCategory)
			.Include(c => c.Customer)
			.Where(c => c.Product.PersonalCompanyCategory.CompanyId == companyId)
			.AsQueryable();

		// "null" ve "all" değerlerini filtre dışında bırak
		customerName = (customerName?.ToLower() == "null" || customerName?.ToLower() == "all") ? null : customerName;
		categoryName = (categoryName?.ToLower() == "null" || categoryName?.ToLower() == "all") ? null : categoryName;
		productName = (productName?.ToLower() == "null" || productName?.ToLower() == "all") ? null : productName;
		search = (search?.ToLower() == "null" || search?.ToLower() == "all") ? null : search;

		// Filtreler
		if (!string.IsNullOrWhiteSpace(customerName))
			query = query.Where(c => c.Customer.CompanyName.Contains(customerName));

		if (!string.IsNullOrWhiteSpace(categoryName))
			query = query.Where(c => c.Product.PersonalCompanyCategory.PersonalCompanyCategoryName.Contains(categoryName));

		if (!string.IsNullOrWhiteSpace(productName))
			query = query.Where(c => c.Product.Name.Contains(productName));

		if (!string.IsNullOrWhiteSpace(search))
		{
			query = query.Where(c =>
				c.Customer.CompanyName.Contains(search) ||
				c.Product.PersonalCompanyCategory.PersonalCompanyCategoryName.Contains(search) ||
				c.Product.Name.Contains(search));
		}

		// DTO'ya projeksiyon
		var projectedQuery = query
			.Select(c => new CheckoutRequestDto
			{
				Id = c.Id,
				CompanyId = c.Product.PersonalCompanyCategory.CompanyId,
				CustomerId = c.CustomerId,
				CustomerCompanyName = c.Customer.CompanyName,
				ProductId = c.ProductId,
				ProductName = c.Product.Name,
				PersonalCompanyCategoryId = c.Product.PersonalCompanyCategoryId,
				PersonalCompanyCategoryName = c.Product.PersonalCompanyCategory.PersonalCompanyCategoryName,
				Gain = c.Gain,
				Expense = c.Expense,
				Note = c.Note,
				DateTime = c.DateTime,
				CreatedTime = c.CreatedTime,
			})
			.OrderByDescending(c => c.CreatedTime);

		var totalItems = await projectedQuery.CountAsync();

		var checkouts = await projectedQuery
			.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
			.Take(paginationRequest.PageSize)
			.ToListAsync();

		var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalItems);

		return new PaginatedListDto<CheckoutRequestDto>(checkouts, paginationMeta);
	}




	public async Task<bool> DeleteCheckoutAsync(string id, string personalCompanyCategoryId)
	{
		var checkout = await _context.Checkouts
			.AsNoTracking()
			.Include(c => c.Product)
			.Include(c => c.Customer)
			.FirstOrDefaultAsync(c => c.Id == id);

		if (checkout == null)
			return false;



		var category = await _context.PersonalCompanyCategories.AsNoTracking().FirstOrDefaultAsync(pcc => pcc.Id == personalCompanyCategoryId);

		if (category != null)
		{
			category.PersonalCompanyCategoryGain -= checkout.Gain ?? 0;
			category.PersonalCompanyCategoryExpense -= checkout.Expense ?? 0;

			if (_context.Entry(category).State == EntityState.Detached)
			{
				_context.PersonalCompanyCategories.Attach(category);
			}

			_context.PersonalCompanyCategories.Update(category);
		}

		var company = await _context.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == checkout.CompanyId);
		if (company != null)
		{
			var tb = checkout.Gain - checkout.Expense;
			company.TotalExpense -= (double)checkout.Expense;
			company.TotalIncome -= (double)checkout.Gain;
			company.TotalBalance -= (double)tb;
			_context.Companies.Update(company);
		}

		var customer = checkout.Customer;
		if (customer != null)
		{
			customer.Expense -= (double)checkout.Expense;
			customer.Profit -= (double)checkout.Gain;

			if (_context.Entry(customer).State == EntityState.Detached)
			{
				_context.Customers.Attach(customer);
			}

			_context.Customers.Update(customer);
		}

		var dailySale = _context.DailySales.AsNoTracking().FirstOrDefault(ds => (ds.Date == checkout.DateTime && ds.PersonalCompanyCategoryId == personalCompanyCategoryId));
		dailySale.SalesCount -= 1;
		dailySale.TotalGain -= (double)checkout.Gain;
		dailySale.TotalExpense -= (double)checkout.Expense;

		_context.Update(dailySale);

		_context.Checkouts.Remove(checkout);
		await _context.SaveChangesAsync();

		return true;
	}


	private async Task<Customer> GetOrAddCustomerAsync(CheckoutRequestDto requestDto)
	{
		var customer = await _context.Customers
		.FirstOrDefaultAsync(c => c.Id == requestDto.CustomerId);


		if (customer == null)
		{
			throw new Exception();
		}
		else
		{
			customer.Profit += (double)requestDto.Gain;
			customer.Expense += (double)requestDto.Expense;
			_context.Customers.Update(customer);
			await _context.SaveChangesAsync();

		}


		return (customer);
	}


	private async Task<(Product, Company, PersonalCompanyCategory, string)> GetOrAddProductAndCompanyAndPersonalCompanyCategoryAsync(CheckoutRequestDto checkoutRequestDto)
	{
		var company = await _context.Companies.FirstOrDefaultAsync(cmp => cmp.Id == checkoutRequestDto.CompanyId);

		if (company == null)
		{
			throw new Exception();
		}
		else
		{
			company.TotalIncome += (double)checkoutRequestDto.Gain;
			company.TotalExpense += (double)checkoutRequestDto.Expense;
			company.TotalBalance += (double)(checkoutRequestDto.Gain - checkoutRequestDto.Expense);
			_context.Companies.Update(company);
		}

		await _context.SaveChangesAsync();
		var (personalCompanyCategory, dailsaleId) = await GetOrAddPersonalCompanyCategoryAsync(checkoutRequestDto, company);

		var product = await GetOrAddProductAsync(checkoutRequestDto, personalCompanyCategory.Id);

		return (product, company, personalCompanyCategory, dailsaleId);

	}

	private async Task<Product> GetOrAddProductAsync(CheckoutRequestDto requestDto, string Id)
	{
		var personalCompanyCategory = await _context.PersonalCompanyCategories
		   .FirstOrDefaultAsync(c => c.Id == Id);

		if (personalCompanyCategory == null)
		{
			throw new Exception("PersonalCompanyCategory bulunamadı.");
		}

		var product = await _context.Products
			.Include(p => p.PersonalCompanyCategory)
			.FirstOrDefaultAsync(p => p.Name == requestDto.ProductName && p.PersonalCompanyCategoryId == Id);

		if (product == null)
		{
			product = new Product
			{
				Id = Guid.NewGuid().ToString(),
				Name = requestDto.ProductName,
				PersonalCompanyCategoryId = personalCompanyCategory.Id,
				Checkouts = new List<Checkout>(),
				Gain = (double)requestDto.Gain,
				Expense = (double)requestDto.Expense,
			};

			await _context.Products.AddAsync(product);
			await _context.SaveChangesAsync();
		}

		return product;
	}



	private async Task<(PersonalCompanyCategory, string dailSaleId)> GetOrAddPersonalCompanyCategoryAsync(CheckoutRequestDto checkoutRequestDto, Company company)
	{
		var personalCompanyCategory = await _context.PersonalCompanyCategories
			.Include(pcc => pcc.DailySales)
			.FirstOrDefaultAsync(pcc =>
				pcc.PersonalCompanyCategoryName == checkoutRequestDto.PersonalCompanyCategoryName &&
				pcc.CompanyId == company.Id);

		//var existsPersonalCompanyCategoryName = await _context.PersonalCompanyCategories.FirstOrDefaultAsync(pcc => pcc.PersonalCompanyCategoryName == personalCompanyCategory.PersonalCompanyCategoryName);

		//if (existsPersonalCompanyCategoryName != null) {
		//	throw new Exception("Category Already Exists");
		//}

		if (personalCompanyCategory == null)
		{
			personalCompanyCategory = new PersonalCompanyCategory
			{
				Id = Guid.NewGuid().ToString(),
				PersonalCompanyCategoryName = checkoutRequestDto.PersonalCompanyCategoryName,
				PersonalCompanyCategoryGain = checkoutRequestDto.Gain ?? 0,
				PersonalCompanyCategoryExpense = checkoutRequestDto.Expense ?? 0,
				CompanyId = company.Id,
				Products = new List<Product>(),
				DailySales = new List<DailySales>(),
				Checkouts = new List<Checkout>()
			};

			await _context.PersonalCompanyCategories.AddAsync(personalCompanyCategory);
		}
		else
		{
			personalCompanyCategory.PersonalCompanyCategoryGain += checkoutRequestDto.Gain ?? 0;
			personalCompanyCategory.PersonalCompanyCategoryExpense += checkoutRequestDto.Expense ?? 0;
		}

		await _context.SaveChangesAsync();


		var saleDateTime = checkoutRequestDto.DateTime.Value;

		var dailySale = personalCompanyCategory.DailySales
			.FirstOrDefault(ds => ds.Date == saleDateTime);

		if (dailySale != null)
		{

			dailySale.SalesCount += 1;
			dailySale.TotalGain += (double)checkoutRequestDto.Gain;
			dailySale.TotalExpense += (double)checkoutRequestDto.Expense;

			_context.DailySales.Update(dailySale);
		}
		else
		{

			dailySale = new DailySales
			{
				Id = Guid.NewGuid().ToString(),
				Date = saleDateTime,
				SalesCount = 1,
				TotalGain = (double)checkoutRequestDto.Gain,
				TotalExpense = (double)checkoutRequestDto.Expense,
				PersonalCompanyCategoryId = personalCompanyCategory.Id
			};

			await _context.DailySales.AddAsync(dailySale);
		}

		await _context.SaveChangesAsync();


		return (personalCompanyCategory, dailySale.Id.ToString());
	}








}