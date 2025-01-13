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
		checkout.Customer = customer;
		checkout.CustomerId = customer.Id;

		var (product, company, personalCompanyCategory) = await GetOrAddProductAndCompanyAndPersonalCompanyCategoryAsync(requestDto);

		
		checkout.ProductId = product.Id;
		checkout.CompanyId = company.Id;
		checkout.PersonalCompanyCategoryId = personalCompanyCategory.Id;


		// Yeni Checkout kaydı ekleniyor
		await _context.Checkouts.AddAsync(checkout);
		await _context.SaveChangesAsync();

		return _mapper.Map<CheckoutRequestDto>(checkout);
	}

	public async Task<PaginatedListDto<CheckoutRequestDto>> GetAllCheckoutsByCompanyAsync(string companyId, PaginationRequest paginationRequest)
	{
		var query = _context.Checkouts
			.Include(c => c.Customer)
			.Include(c => c.Product)
			.ThenInclude(p => p.PersonalCompanyCategory)
			.Where(c => c.Product.PersonalCompanyCategory.CompanyId == companyId)
			.Select(c => new CheckoutRequestDto
			{
				Id = c.Id,
				CompanyId = c.Product.PersonalCompanyCategory.CompanyId,
				CompanyName = c.Product.PersonalCompanyCategory.Company.CompanyName,
				CustomerId = c.CustomerId,
				CustomerName = c.Customer.FullName,
				CustomerNumber = c.Customer.PhoneNumber,
				CustomerCompanyName = c.Customer.CompanyName,
				ProductId = c.ProductId,
				ProductName = c.Product.Name,
				PersonalCompanyCategoryId = c.Product.PersonalCompanyCategoryId,
				PersonalCompanyCategoryName = c.Product.PersonalCompanyCategory.PersonalCompanyCategoryName, 
				Gain = c.Gain,
				Expense = c.Expense,
				Note = c.Note,
				DateTime = c.DateTime
			})
			.AsQueryable();

		var totalItems = await query.CountAsync();

		var checkouts = await query
			.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
			.Take(paginationRequest.PageSize)
			.ToListAsync();

		var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalItems);

		return new PaginatedListDto<CheckoutRequestDto>(checkouts, paginationMeta);
	}


	//public async Task<CheckoutRequestDto> GetCheckoutByIdAsync(string id)
	//{
	//	var checkout = await _context.Checkouts
	//		.Include(c => c.Customer)
	//		.Include(c => c.Product)
	//		.ThenInclude(p => p.Category)
	//		.FirstOrDefaultAsync(c => c.Id == id);

	//	if (checkout == null)
	//		throw new ArgumentException($"Checkout with ID {id} not found.");

	//	return _mapper.Map<CheckoutRequestDto>(checkout);
	//}



	//public async Task<CheckoutRequestDto> UpdateCheckoutAsync(string id, CheckoutRequestDto requestDto)
	//{
	//	var checkout = await _context.Checkouts
	//		.Include(c => c.Product)
	//		.ThenInclude(p => p.PersonalCompanyCategory)
	//		.FirstOrDefaultAsync(c => c.Id == id);

	//	if (checkout == null)
	//		throw new ArgumentException($"Checkout with ID {id} not found.");

	//	var oldProduct = checkout.Product;
	//	var oldCategoryCompany = await _context.PersonalCompanyCategories
	//		.FirstOrDefaultAsync(pcc => pcc.PersonalCompanyCategoryName == oldProduct.PersonalCompanyCategory.PersonalCompanyCategoryName);

	//	if (oldCategoryCompany != null)
	//	{
	//		oldCategoryCompany.PersonalCompanyCategoryGain -= checkout.Gain ?? 0;
	//		oldCategoryCompany.PersonalCompanyCategoryExpense -= checkout.Expense ?? 0;

	//		_context.PersonalCompanyCategories.Update(oldCategoryCompany);
	//	}

	//	_mapper.Map(requestDto, checkout);

	//	var customer = await GetOrAddCustomerAsync(requestDto);
	//	checkout.CustomerId = customer.Id;
	//	checkout.Customer.PhoneNumber = customer.PhoneNumber;
	//	checkout.Customer = customer;

	//	var (product, company, personalCompanyCategory) = await GetOrAddProductAndCompanyAndPersonalCompanyCategoryAsync(requestDto);

	//	_context.Checkouts.Update(checkout);
	//	await _context.SaveChangesAsync();

	//	return _mapper.Map<CheckoutRequestDto>(checkout);
	//}

	public async Task<bool> DeleteCheckoutAsync(string id)
	{

		var checkout = await _context.Checkouts
		.Include(c => c.Product)
		.ThenInclude(p => p.PersonalCompanyCategory)
		.FirstOrDefaultAsync(c => c.Id == id);

		if (checkout == null)
			return false;

		var category = checkout.Product.PersonalCompanyCategory;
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

		var company = await _context.Companies.FirstOrDefaultAsync(c=> c.Id == checkout.CompanyId);
		
		var tb = checkout.Gain - checkout.Expense;
		company.TotalBalance -= (double)tb;
		_context.Companies.Update(company);
		_context.Checkouts.Remove(checkout);
		await _context.SaveChangesAsync();

		return true;
	}

	private async Task<Customer> GetOrAddCustomerAsync(CheckoutRequestDto requestDto)
	{
		//var company = await _context.Companies.FirstOrDefaultAsync(cmp => cmp.CompanyName == requestDto.CompanyName);
		var customer = await _context.Customers
		.FirstOrDefaultAsync(c => c.FullName == requestDto.CustomerName);
		//if (company == null)
		//{
		//	company = new Company
		//	{
		//		Id = Guid.NewGuid().ToString(),
		//		CompanyName = requestDto.CompanyName,



		//	};
		//	await _context.Companies.AddAsync(company);
		//	await _context.SaveChangesAsync();
		//}



		if (customer == null)
		{
			customer = new Customer
			{
				Id = Guid.NewGuid().ToString(),
				FullName = requestDto.CustomerName,
				PhoneNumber = requestDto.CustomerNumber,
				CompanyName = requestDto.CustomerCompanyName,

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

		return (customer);
	}


	private async Task<(Product, Company, PersonalCompanyCategory)> GetOrAddProductAndCompanyAndPersonalCompanyCategoryAsync(CheckoutRequestDto checkoutRequestDto)
	{
		var company = await _context.Companies.FirstOrDefaultAsync(cmp => cmp.CompanyName == checkoutRequestDto.CompanyName);
		var totalBalance = checkoutRequestDto.Gain - checkoutRequestDto.Expense;
		if (company == null)
		{
			company = new Company
			{
				Id = Guid.NewGuid().ToString(),
				CompanyName = checkoutRequestDto.CompanyName,
				
				Checkouts = new List<Checkout>(),
			};
			await _context.Companies.AddAsync(company);
			if (_context.Entry(company).State == EntityState.Detached)
			{
				_context.Companies.Attach(company);
			}


			company.TotalBalance = (double)totalBalance;

			
		}
		else
		{
			company.TotalBalance += (double)totalBalance;
			_context.Companies.Update(company);
		}

		await _context.SaveChangesAsync();
		var personalCompanyCategory = await GetOrAddPersonalCompanyCategoryAsync(checkoutRequestDto, company);

		var product = await GetOrAddProductAsync(checkoutRequestDto, personalCompanyCategory.Id);

		return (product, company, personalCompanyCategory);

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
			.FirstOrDefaultAsync(p => p.Name == requestDto.ProductName);

		if (product == null)
		{
			product = new Product
			{
				Id = Guid.NewGuid().ToString(),
				Name = requestDto.ProductName,
				PersonalCompanyCategoryId = personalCompanyCategory.Id,
				Checkouts = new List<Checkout>(),
			};

			await _context.Products.AddAsync(product);
			await _context.SaveChangesAsync();
		}

		return product;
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


	private async Task<PersonalCompanyCategory> GetOrAddPersonalCompanyCategoryAsync(CheckoutRequestDto checkoutRequestDto, Company company)
	{
		// Kategori kontrolü
		var personalCompanyCategory = await _context.PersonalCompanyCategories
			.Include(pcc => pcc.DailySales) // DailySales ilişkilendirilir
			.FirstOrDefaultAsync(pcc =>
				pcc.PersonalCompanyCategoryName == checkoutRequestDto.PersonalCompanyCategoryName &&
				pcc.CompanyId == company.Id);

		if (personalCompanyCategory == null)
		{
			// Eğer kategori yoksa yeni bir kategori oluştur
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

			// Yeni kategori eklenir
			await _context.PersonalCompanyCategories.AddAsync(personalCompanyCategory);
		}
		else
		{
			// Eğer kategori zaten varsa, Gain ve Expense değerlerini günceller
			personalCompanyCategory.PersonalCompanyCategoryGain += checkoutRequestDto.Gain ?? 0;
			personalCompanyCategory.PersonalCompanyCategoryExpense += checkoutRequestDto.Expense ?? 0;
		}

		// Değişiklikleri kaydetmeden önce kategori ID'sini garanti altına alıyoruz
		await _context.SaveChangesAsync();

		// DailySales kontrolü
		var dailySale = personalCompanyCategory.DailySales
			.FirstOrDefault(ds =>
				ds.Year == checkoutRequestDto.DateTime.Value.Year &&
				ds.Month == checkoutRequestDto.DateTime.Value.Month &&
				ds.Day == checkoutRequestDto.DateTime.Value.Day);

		if (dailySale != null)
		{
			// Günlük satış verisi varsa, satış sayısı artırılır
			dailySale.SalesCount += 1;
		}
		else
		{
			// Günlük satış verisi yoksa, yeni bir DailySales kaydı oluşturulur
			dailySale = new DailySales
			{
				Id = Guid.NewGuid().ToString(),
				Year = checkoutRequestDto.DateTime.Value.Year,
				Month = checkoutRequestDto.DateTime.Value.Month,
				Day = checkoutRequestDto.DateTime.Value.Day,
				SalesCount = 1,
				PersonalCompanyCategoryId = personalCompanyCategory.Id // ForeignKey atanıyor
			};

			await _context.DailySales.AddAsync(dailySale);
		}

		// Değişiklikler kaydedilir
		await _context.SaveChangesAsync();

		return personalCompanyCategory;
	}



	private async Task<CategoryCompany> GetOrAddCategoryCompanyAsync(string categoryName, CheckoutRequestDto requestDto)
	{
		var categoryCompany = await _context.CategoryCompanies
			.Include(c => c.Company)
			.Include(c => c.DailySales)
			.FirstOrDefaultAsync(c => c.CategoryCompanyName == categoryName);

		if (categoryCompany == null)
		{
			categoryCompany = new CategoryCompany
			{
				Id = Guid.NewGuid().ToString(),
				CategoryCompanyName = categoryName,
				CategoryGain = requestDto.Gain ?? 0,
				CategoryExpense = requestDto.Expense ?? 0,
				DailySales = new List<DailySales>()
			};

			await _context.CategoryCompanies.AddAsync(categoryCompany);
			await _context.SaveChangesAsync();
		}
		else
		{
			categoryCompany.CategoryGain += requestDto.Gain ?? 0;
			categoryCompany.CategoryExpense += requestDto.Expense ?? 0;
		}


		var dailySale = categoryCompany.DailySales.FirstOrDefault(ds =>
			ds.Year == requestDto.DateTime.Value.Year &&
			ds.Month == requestDto.DateTime.Value.Month &&
			ds.Day == requestDto.DateTime.Value.Day);

		if (dailySale != null)
		{
			dailySale.SalesCount += 1;
		}
		else
		{
			dailySale = new DailySales
			{
				Year = requestDto.DateTime.Value.Year,
				Month = requestDto.DateTime.Value.Month,
				Day = requestDto.DateTime.Value.Day,
				SalesCount = 1,
				//CategoryCompanyId = categoryCompany.Id
			};
			categoryCompany.DailySales.Add(dailySale);
			_context.DailySales.Add(dailySale);
			await _context.SaveChangesAsync();
		}

		return categoryCompany;
	}



}
