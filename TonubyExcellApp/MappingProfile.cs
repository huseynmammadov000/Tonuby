using AutoMapper;
using TonubyExcellApp.Models.DTOs.Category;
using TonubyExcellApp.Models.DTOs.Checkout;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.Entities;



public class MappingProfile : Profile
{
	public MappingProfile()
	{
		// CheckoutRequestDto -> Checkout
		CreateMap<Category, CategoryDto>().ReverseMap();

		// Product Mapping
		CreateMap<Product, ProductDto>()
	.ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.CategoryName : null))
	.ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
	.ReverseMap();


		// Customer Mapping
		CreateMap<Customer, CustomerDto>()
		   .ForMember(dest => dest.ReferanceId, opt => opt.MapFrom(src => src.ReferanceId))
		   .ForMember(dest => dest.ReferanceName, opt => opt.MapFrom(src => src.Referance.ReferanceName))
		   .ReverseMap() // CustomerDto → Customer
		   .ForMember(dest => dest.Referance, opt => opt.Ignore()) 
		   .ForMember(dest => dest.Checkouts, opt => opt.Ignore());

		CreateMap<Checkout, CheckoutRequestDto>()
		.ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.FullName))
		.ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
		.ReverseMap()
		.ForMember(dest => dest.Customer, opt => opt.Ignore()) 
		.ForMember(dest => dest.Product, opt => opt.Ignore());
	}
}

