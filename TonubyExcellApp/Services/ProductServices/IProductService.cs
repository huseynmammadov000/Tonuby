using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.Product;

namespace TonubyExcellApp.Services.ProductServices
{
	public interface IProductService
	{
		Task<List<ProductSalesDto>> GetProductSalesReportAsync(int year, int month, int topN);
		Task<ProductDto> CreateProductAsync(ProductDto productDto);
		Task<PaginatedListDto<ProductDto>> GetAllProductsPaginationAsync(PaginationRequest paginationRequest);
		Task<List<ProductDto>> GetAllProductsAsync();
		Task<ProductDto> GetProductByIdAsync(string id);
		Task<ProductDto> UpdateProductAsync(string id, ProductDto productDto);
		Task<bool> DeleteProductAsync(string id);
		Task<List<ProductDto>> GetProductsByCategoryNameAsync(string categoryName);
	}
}
