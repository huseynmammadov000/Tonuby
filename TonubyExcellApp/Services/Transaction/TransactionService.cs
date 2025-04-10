using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Data;
using TonubyExcellApp.Models.DTOs.Checkout;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.Transaction;
using TonubyExcellApp.Models.Entities;

namespace TonubyExcellApp.Services.Transaction;

public class TransactionService : ITransactionService
{
	private readonly IMapper _mapper;
	private readonly AppDbContext _context;
	private readonly ICheckoutService _checkoutService;

	public TransactionService(IMapper mapper, AppDbContext context, ICheckoutService checkoutService)
	{
		_mapper = mapper;
		_context = context;
		_checkoutService = checkoutService;
	}

	public async Task<TransactionRequestDto> CreateTransactionAsync(TransactionRequestDto requestDto)
	{
		var transaction = _mapper.Map<Models.Entities.Transaction>(requestDto);
		transaction.Id = Guid.NewGuid().ToString();

		var customer = await GetOrAddCustomerAsync(requestDto);
		transaction.CustomerId = customer.Id;
		await _context.Transactions.AddAsync(transaction);
		await _context.SaveChangesAsync();

		var (product, company, personalCompanyCategory) = await GetOrAddProductAndCompanyAndPersonalCompanyCategoryAsync(requestDto);


		transaction.ProductId = product.Id;
		transaction.CompanyId = company.Id;
		transaction.PersonalCompanyCategoryId = personalCompanyCategory.Id;
		transaction.CreatedTime = DateTime.Now;

		_context.Transactions.Update(transaction);
		await _context.SaveChangesAsync();

		return _mapper.Map<TransactionRequestDto>(transaction);
	}


	private async Task<Customer> GetOrAddCustomerAsync(TransactionRequestDto requestDto)
	{
		var customer = await _context.Customers
		.FirstOrDefaultAsync(c => c.Id == requestDto.CustomerId);


		if (customer == null)
		{
			throw new Exception();
		}

		return (customer);
	}


	private async Task<(Product, Company, PersonalCompanyCategory)> GetOrAddProductAndCompanyAndPersonalCompanyCategoryAsync(TransactionRequestDto transactionRequestDto)
	{
		var company = await _context.Companies.FirstOrDefaultAsync(cmp => cmp.Id == transactionRequestDto.CompanyId);
		var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.CompanyId == transactionRequestDto.CompanyId && t.CustomerId == transactionRequestDto.CustomerId && t.PersonalCompanyCategoryId == transactionRequestDto.PersonalCompanyCategoryId);

		if (company == null)
		{
			throw new Exception();
		}
		else
		{
			company.TotalPayable += (double)transactionRequestDto.Payable;
			company.TotalPayableReceivable += (double)transactionRequestDto.Receivable;
			company.TotalPayableReceivable += (double)(transactionRequestDto.Receivable - transactionRequestDto.Payable);
			_context.Companies.Update(company);
		}

		await _context.SaveChangesAsync();
		var personalCompanyCategory = await GetOrAddPersonalCompanyCategoryAsync(transactionRequestDto, company);

		var product = await GetOrAddProductAsync(transactionRequestDto, personalCompanyCategory.Id);

		return (product, company, personalCompanyCategory);

	}
	private async Task<Product> GetOrAddProductAsync(TransactionRequestDto requestDto, string Id)
	{
		var personalCompanyCategory = await _context.PersonalCompanyCategories
		   .FirstOrDefaultAsync(c => c.Id == Id);

		if (personalCompanyCategory == null)
		{
			throw new Exception("PersonalCompanyCategory not found.");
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

			};

			await _context.Products.AddAsync(product);
			await _context.SaveChangesAsync();
		}

		return product;
	}


	private async Task<PersonalCompanyCategory> GetOrAddPersonalCompanyCategoryAsync(TransactionRequestDto checkoutRequestDto, Company company)
	{
		var personalCompanyCategory = await _context.PersonalCompanyCategories
			.Include(pcc => pcc.DailySales)
			.FirstOrDefaultAsync(pcc =>
				pcc.PersonalCompanyCategoryName == checkoutRequestDto.PersonalCompanyCategoryName &&
				pcc.CompanyId == company.Id);


		if (personalCompanyCategory == null)
		{
			personalCompanyCategory = new PersonalCompanyCategory
			{
				Id = Guid.NewGuid().ToString(),
				PersonalCompanyCategoryName = checkoutRequestDto.PersonalCompanyCategoryName,
				PersonalCompanyCategoryReceiveable = checkoutRequestDto.Receivable ?? 0,
				PersonalCompanyCategoryPayable = checkoutRequestDto.Payable ?? 0,
				PersonalCompanyCategoryExpense = 0,
				PersonalCompanyCategoryGain = 0,
				CompanyId = company.Id,
				Products = new List<Product>(),
				DailySales = new List<DailySales>(),
				Checkouts = new List<Checkout>()
			};

			await _context.PersonalCompanyCategories.AddAsync(personalCompanyCategory);
		}
		else
		{
			personalCompanyCategory.PersonalCompanyCategoryReceiveable += checkoutRequestDto.Receivable ?? 0;
			personalCompanyCategory.PersonalCompanyCategoryPayable += checkoutRequestDto.Payable ?? 0;
		}

		await _context.SaveChangesAsync();




		return (personalCompanyCategory);
	}

	public async Task<PaginatedListDto<TransactionRequestDto>> GetAllTransactionByCompanyAsync(
		string companyId,
		PaginationRequest paginationRequest,
		string customerName = null,
		string categoryName = null,
		string productName = null,
		string search = "all")
	{
		var query = _context.Transactions
			.Include(c => c.Product)
			.ThenInclude(p => p.PersonalCompanyCategory)
			.Include(c => c.Customer)
			.Where(c => c.Product.PersonalCompanyCategory.CompanyId == companyId)
			.AsQueryable();

		customerName = (customerName?.ToLower() == "null" || customerName?.ToLower() == "all") ? null : customerName;
		categoryName = (categoryName?.ToLower() == "null" || categoryName?.ToLower() == "all") ? null : categoryName;
		productName = (productName?.ToLower() == "null" || productName?.ToLower() == "all") ? null : productName;
		search = (search?.ToLower() == "null" || search?.ToLower() == "all") ? null : search;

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
			.Select(c => new TransactionRequestDto
			{
				Id = c.Id,
				CompanyId = c.Product.PersonalCompanyCategory.CompanyId,
				CustomerId = c.CustomerId,
				CustomerCompanyName = c.Customer.CompanyName,
				ProductId = c.ProductId,
				ProductName = c.Product.Name,
				PersonalCompanyCategoryId = c.Product.PersonalCompanyCategoryId,
				PersonalCompanyCategoryName = c.Product.PersonalCompanyCategory.PersonalCompanyCategoryName,
				Receivable = c.Receivable,
				Payable = c.Payable,
				Note = c.Note,
				DateTime = c.DateTime,
				CreatedTime = c.CreatedTime,
			})
			.OrderByDescending(c => c.CreatedTime);

		var totalItems = await projectedQuery.CountAsync();

		var transactions = await projectedQuery
			.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
			.Take(paginationRequest.PageSize)
			.ToListAsync();

		var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalItems);

		return new PaginatedListDto<TransactionRequestDto>(transactions, paginationMeta);
	}



	public async Task<bool> DeleteTransactionAsync(string id)
	{
		var transaction = await _context.Transactions
			.AsNoTracking()
			.FirstOrDefaultAsync(c => c.Id == id);

		if (transaction == null)
			return false;

		_context.Transactions.Remove(transaction);
		await _context.SaveChangesAsync();

		return true;
	}

	public async Task CheckTransaction(string transactionId)
	{
		var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.Id == transactionId);

		if (transaction == null)
			throw new Exception("Transation not found");
		if (transaction.Payable <=0 && transaction.Receivable <= 0)
			await DeleteTransactionAsync(transactionId);

	}

	public async Task<CheckoutRequestDto> CreateCheckoutToTransactionAsync(CheckoutRequestDto requestDto)
	{
		var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.Id == requestDto.TransactionId);

		if (transaction == null)
			throw new Exception("Transation not found");

	



		var result = await _checkoutService.CreateCheckoutAsync(requestDto);

		if ((transaction.Payable - (double)requestDto.Expense >= 0) || (transaction.Receivable - (double)requestDto.Gain >= 0))
		{
			if (requestDto.Gain != 0)
				transaction.Receivable -= (double)requestDto.Gain;
			else if (requestDto.Expense != 0)
				transaction.Payable -= (double)requestDto.Expense;
		}

	
		_context.Transactions.Update(transaction);
		await _context.SaveChangesAsync();


		return result;

	}

	public async Task<TransactionReport> TransactionReportAsync(string companyId, string customerId, string categoryId)
	{
		var query = _context.Transactions
			.Include(c => c.Customer)
			.Include(p => p.PersonalCompanyCategory)
			.Where(t => t.CompanyId == companyId)
			.AsQueryable();

		// Eğer müşteri ID'si 'all' değilse filtrele
		if (!string.IsNullOrWhiteSpace(customerId) && customerId != "all")
			query = query.Where(t => t.CustomerId.Contains(customerId));

		// Eğer kategori ID'si 'all' değilse filtrele
		if (!string.IsNullOrWhiteSpace(categoryId) && categoryId != "all")
			query = query.Where(t => t.PersonalCompanyCategoryId.Contains(categoryId));

		// Payable ve Receivable toplamlarını hesapla
		var payableTotal = await query.SumAsync(t => t.Payable);  // Payable toplamı
		var receivableTotal = await query.SumAsync(t => t.Receivable);  // Receivable toplamı

		// TransactionReport modelini oluştur
		var transactionReport = new TransactionReport
		{
			Payable = (double)payableTotal,
			Receivable = (double)receivableTotal
		};

		return transactionReport;
	}

}
