using AutoMapper;
using TonubyExcellApp.Models.DTOs.Category;
using TonubyExcellApp.Models.DTOs.CategoryCompany;
using TonubyExcellApp.Models.DTOs.Checkout;
using TonubyExcellApp.Models.DTOs.Company;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.MoneyStorage;
using TonubyExcellApp.Models.DTOs.PersonalCompanyCategory;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.Entities;
using TonubyExcellApp.Models.Enums;



public class MappingProfile : Profile
{
	public MappingProfile()
	{
		CreateMap<Category, CategoryDto>().ReverseMap();

		CreateMap<PersonalCompanyCategory, PersonalCompanyCategoryDto>()
		   .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company.CompanyName)) // Şirket adını mapliyoruz
		   .ForMember(dest => dest.DailySales, opt => opt.MapFrom(src => src.DailySales)) // Günlük satışları mapliyoruz
		   .ForMember(dest => dest.Description, opt => opt.Ignore()) // Description için özel bir kaynak yok, isterseniz ekleyebilirsiniz
		   .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedTime)); // Oluşturulma tarihini base entity'den alıyoruz

		// PersonalCompanyCategoryDto -> PersonalCompanyCategory
		CreateMap<PersonalCompanyCategoryDto, PersonalCompanyCategory>()
			.ForMember(dest => dest.Company, opt => opt.Ignore()) // Şirket nesnesini manuel set edeceğiz
			.ForMember(dest => dest.DailySales, opt => opt.Ignore()) // Günlük satışları manuel set edeceğiz
			.ForMember(dest => dest.Products, opt => opt.Ignore()) // Ürünleri manuel set edeceğiz
			.ForMember(dest => dest.Checkouts, opt => opt.Ignore()) // Checkouts'ları manuel set edeceğiz
			.ForMember(dest => dest.CreatedTime, opt => opt.MapFrom(src => src.CreatedDate ?? DateTime.Now)); // Eğer DTO'da CreatedDate yoksa mevcut tarihi alıyoruz
																											  //	CreateMap<Product, ProductDto>()
																											  //.ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.CategoryName : null))
																											  //.ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
																											  //.ReverseMap();



		//	CreateMap<Company, CompanyDto>()
		//		.ForMember(dest => dest.CategoryCompanyNames, opt => opt.Ignore())
		//		.ReverseMap()
		//		.ForMember(dest => dest.CategoryCompanies, opt => opt.Ignore()); 


		CreateMap<CategoryCompany, CategoryCompanyDto>().ReverseMap();

		//CreateMap<Customer, CustomerDto>()
		//   .ForMember(dest => dest.ReferanceId, opt => opt.MapFrom(src => src.ReferanceId))
		//   .ForMember(dest => dest.ReferanceName, opt => opt.MapFrom(src => src.Referance.ReferanceName))
		//   .ReverseMap()
		//   .ForMember(dest => dest.Referance, opt => opt.Ignore())
		//   .ForMember(dest => dest.Checkouts, opt => opt.Ignore());


		CreateMap<Checkout, CheckoutRequestDto>()
				   .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
				   .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
				   .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company.CompanyName))
				   .ForMember(dest => dest.PersonalCompanyCategoryId, opt => opt.MapFrom(src => src.PersonalCompanyCategoryId))
				   .ForMember(dest => dest.PersonalCompanyCategoryName, opt => opt.MapFrom(src => src.PersonalCompanyCategory.PersonalCompanyCategoryName))
				   .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId))
				   .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.FullName))
				   .ForMember(dest => dest.CustomerNumber, opt => opt.MapFrom(src => src.Customer.PhoneNumber))
				   .ForMember(dest => dest.CustomerCompanyName, opt => opt.MapFrom(src => src.CustomerCompanyName))
				   .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
				   .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
				   .ForMember(dest => dest.Gain, opt => opt.MapFrom(src => src.Gain))
				   .ForMember(dest => dest.Expense, opt => opt.MapFrom(src => src.Expense))
				   .ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note))
				   .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.DateTime));

		// DTO -> Entity Mapping
		CreateMap<CheckoutRequestDto, Checkout>()
	.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
	.ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))
	.ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId))
	.ForMember(dest => dest.CustomerCompanyName, opt => opt.MapFrom(src => src.CustomerCompanyName))
	.ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
	.ForMember(dest => dest.PersonalCompanyCategoryId, opt => opt.MapFrom(src => src.PersonalCompanyCategoryId))
	.ForPath(dest => dest.PersonalCompanyCategory.PersonalCompanyCategoryName, opt => opt.MapFrom(src => src.PersonalCompanyCategoryName))
	.ForMember(dest => dest.Gain, opt => opt.MapFrom(src => src.Gain ?? 0)) // Default 0
	.ForMember(dest => dest.Expense, opt => opt.MapFrom(src => src.Expense ?? 0)) // Default 0
	.ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note))
	.ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.DateTime));
		CreateMap<MoneyStorage, MoneyStorageDto>().ReverseMap();


		CreateMap<Company, CompanyDto>()
	.ForMember(
		dest => dest.PersonalCompanyCategoryNames, // Hedef DTO'nun alanı
		opt => opt.MapFrom(
			src => src.PersonalCompanyCategories.Select(c => c.PersonalCompanyCategoryName) // Kaynak modelin alanını seçiyoruz
		)
	)
	.ReverseMap()
	.ForPath(
		src => src.PersonalCompanyCategories, // Kaynak modeldeki alan
		opt => opt.MapFrom(
			dest => dest.PersonalCompanyCategoryNames.Select(name => new PersonalCompanyCategory
			{
				PersonalCompanyCategoryName = name // DTO'dan gelen isimleri modele dönüştürüyoruz
			})
		)
	);

		CreateMap<Product, ProductDto>()
				.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
				.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
				.ForMember(dest => dest.PersonalCompanyCategoryId,
						   opt => opt.MapFrom(src => src.PersonalCompanyCategoryId))
				.ForMember(dest => dest.PersonalCompanyCategoryName,
						   opt => opt.MapFrom(src => src.PersonalCompanyCategory != null
							   ? src.PersonalCompanyCategory.PersonalCompanyCategoryName
							   : null));

		// ProductDto -> Product Mapping
		CreateMap<ProductDto, Product>()
			.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
			.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
			.ForMember(dest => dest.PersonalCompanyCategoryId,
					   opt => opt.MapFrom(src => src.PersonalCompanyCategoryId))
			.ForMember(dest => dest.PersonalCompanyCategory, opt => opt.Ignore()) // PersonalCompanyCategory manuel bağlanmalı
			.ForMember(dest => dest.Checkouts, opt => opt.Ignore()); // Checkouts manuel ayarlanmalı

		CreateMap<Customer, CustomerDto>()
			.ForMember(dest => dest.ReferanceName, opt => opt.MapFrom(src => src.Referance != null ? src.Referance.ReferanceName : null))
			.ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.HasValue ? src.Status : EnumStatus.Undiscussed)) // Gelen değeri al, yoksa Active yap
			.ForMember(dest => dest.Profit, opt => opt.MapFrom(src => src.Profit ?? 0))
			.ForMember(dest => dest.Expense, opt => opt.MapFrom(src => src.Expense ?? 0))
			.ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note ?? string.Empty))
			.ReverseMap();

	}

	//.ForMember(dest => dest.CategoryCompanies, opt => opt.Ignore()); 

}


