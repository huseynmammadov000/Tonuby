using System.Threading.Tasks;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Models.Entities;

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
		//Task<bool> DeleteProductAsync(string id);
		Task<bool> DeleteProductAsync(string productId);
		Task<List<ProductDto>> GetProductsByCategoryNameAsync(string categoryName,string companyId);
		Task<List<ProductSalesDto>> GetProductsByDateAsync(string companyId, DateTime startDate, DateTime endDate);

		Task<List<ProductDto>> GetProductsByCompanyId(string companyId);
	}
}
