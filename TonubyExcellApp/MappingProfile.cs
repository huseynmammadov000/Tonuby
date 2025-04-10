using AutoMapper;
using TonubyExcellApp.Models.DTOs.Category;
using TonubyExcellApp.Models.DTOs.Checkout;
using TonubyExcellApp.Models.DTOs.Company;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.MoneyStorage;
using TonubyExcellApp.Models.DTOs.MoneyTransferData;
using TonubyExcellApp.Models.DTOs.PersonalCompanyCategory;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.DTOs.Transaction;
using TonubyExcellApp.Models.Entities;
using TonubyExcellApp.Models.Enums;



public class MappingProfile : Profile
{
	public MappingProfile()
	{

		CreateMap<PersonalCompanyCategory, PersonalCompanyCategoryDto>()
		   .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company.CompanyName))
		   .ForMember(dest => dest.DailySales, opt => opt.MapFrom(src => src.DailySales))
		   .ForMember(dest => dest.Description, opt => opt.Ignore())
		   .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedTime));

		CreateMap<PersonalCompanyCategoryDto, PersonalCompanyCategory>()
			.ForMember(dest => dest.Company, opt => opt.Ignore())
			.ForMember(dest => dest.DailySales, opt => opt.Ignore())
			.ForMember(dest => dest.Products, opt => opt.Ignore())
			.ForMember(dest => dest.Checkouts, opt => opt.Ignore())
			.ForMember(dest => dest.CreatedTime, opt => opt.MapFrom(src => src.CreatedDate ?? DateTime.Now));
		CreateMap<DailySales, DailySalesDto>();


		CreateMap<Checkout, CheckoutRequestDto>()
				   .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
				   .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
				   .ForMember(dest => dest.PersonalCompanyCategoryId, opt => opt.MapFrom(src => src.PersonalCompanyCategoryId))
				   .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId))

				   .ForMember(dest => dest.CustomerCompanyName, opt => opt.MapFrom(src => src.CustomerCompanyName))
				   .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
				   .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
				   .ForMember(dest => dest.Gain, opt => opt.MapFrom(src => src.Gain))
				   .ForMember(dest => dest.Expense, opt => opt.MapFrom(src => src.Expense))
				   .ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note))
				   .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.DateTime));

		CreateMap<Transaction, TransactionRequestDto>()
			   .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
			   .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
			   .ForMember(dest => dest.PersonalCompanyCategoryId, opt => opt.MapFrom(src => src.PersonalCompanyCategoryId))
			   .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId))

			   .ForMember(dest => dest.CustomerCompanyName, opt => opt.MapFrom(src => src.CustomerCompanyName))
				.ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
				   .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
			   .ForMember(dest => dest.Receivable, opt => opt.MapFrom(src => src.Receivable))
			   .ForMember(dest => dest.Payable, opt => opt.MapFrom(src => src.Payable))
			   .ForMember(dest => dest.isPaid, opt => opt.MapFrom(src => src.isPaid))
			   .ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note))
			   .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.DateTime));


		CreateMap<CheckoutRequestDto, Checkout>()
	.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
	.ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
	.ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId))
	.ForMember(dest => dest.CustomerCompanyName, opt => opt.MapFrom(src => src.CustomerCompanyName))
	.ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
	.ForMember(dest => dest.PersonalCompanyCategoryId, opt => opt.MapFrom(src => src.PersonalCompanyCategoryId))
	.ForMember(dest => dest.Gain, opt => opt.MapFrom(src => src.Gain ?? 0))
	.ForMember(dest => dest.Expense, opt => opt.MapFrom(src => src.Expense ?? 0))
	.ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note))
	.ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.DateTime));

		CreateMap<TransactionRequestDto, Transaction>()
.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
.ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
.ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId))
.ForMember(dest => dest.CustomerCompanyName, opt => opt.MapFrom(src => src.CustomerCompanyName))
.ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
.ForMember(dest => dest.PersonalCompanyCategoryId, opt => opt.MapFrom(src => src.PersonalCompanyCategoryId))
.ForMember(dest => dest.Receivable, opt => opt.MapFrom(src => src.Receivable ?? 0))
.ForMember(dest => dest.Payable, opt => opt.MapFrom(src => src.Payable ?? 0))
.ForMember(dest => dest.isPaid, opt => opt.MapFrom(src => src.isPaid))
.ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note))
.ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.DateTime));




		CreateMap<MoneyStorage, MoneyStorageDto>().ReverseMap();


		CreateMap<Company, CompanyDto>()
			.ForMember(dest => dest.TotalExpense, opt => opt.MapFrom(src => src.TotalExpense))
			.ForMember(dest => dest.TotalIncome, opt => opt.MapFrom(src => src.TotalIncome))
			.ForMember(dest => dest.TotalBalance, opt => opt.MapFrom(src => src.TotalBalance))
	.ForMember(
		dest => dest.PersonalCompanyCategoryNames,
		opt => opt.MapFrom(
			src => src.PersonalCompanyCategories.Select(c => c.PersonalCompanyCategoryName))).ReverseMap()
	.ForPath(
		src => src.PersonalCompanyCategories,
		opt => opt.MapFrom(
			dest => dest.PersonalCompanyCategoryNames.Select(name => new PersonalCompanyCategory
			{
				PersonalCompanyCategoryName = name
			})
		)
	);
		CreateMap<Referance, ReferanceDto>().ReverseMap();
		CreateMap<Product, ProductDto>()
				.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
				.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
				.ForMember(dest => dest.PersonalCompanyCategoryId,
						   opt => opt.MapFrom(src => src.PersonalCompanyCategoryId))
				.ForMember(dest => dest.PersonalCompanyCategoryName,
						   opt => opt.MapFrom(src => src.PersonalCompanyCategory != null
							   ? src.PersonalCompanyCategory.PersonalCompanyCategoryName
							   : null));

		CreateMap<ProductDto, Product>()
			.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
			.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
			.ForMember(dest => dest.PersonalCompanyCategoryId,
					   opt => opt.MapFrom(src => src.PersonalCompanyCategoryId))
			.ForMember(dest => dest.PersonalCompanyCategory, opt => opt.Ignore())
			.ForMember(dest => dest.Checkouts, opt => opt.Ignore());

		CreateMap<Customer, CustomerDto>()
			.ForMember(dest => dest.ReferanceName, opt => opt.MapFrom(src => src.Referance != null ? src.Referance.ReferanceName : null))
			 .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.CompanyName))
			.ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.HasValue ? src.Status : EnumStatus.Undiscussed))
			.ForMember(dest => dest.Profit, opt => opt.MapFrom(src => src.Profit ?? 0))
			.ForMember(dest => dest.Expense, opt => opt.MapFrom(src => src.Expense ?? 0))
			.ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note ?? string.Empty))
			.ForMember(dest => dest.CreatedTime, opt => opt.MapFrom(src => src.CreatedTime))
			.ReverseMap();

		CreateMap<MoneyTransferData, MoneyTransferDataDto>().ReverseMap();

	}



}


