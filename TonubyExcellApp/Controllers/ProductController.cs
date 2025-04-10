using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.Product;
using TonubyExcellApp.Services.ProductServices;

namespace TonubyExcellApp.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	//[Authorize]
	public class ProductController : ControllerBase
	{
		private readonly IProductService _productService;

		public ProductController(IProductService productService)
		{
			_productService = productService;
		}

		[HttpPost("create-product")]
		public async Task<IActionResult> CreateProduct([FromBody] ProductDto productDto)
		{
			var createdProduct = await _productService.CreateProductAsync(productDto);
			return Ok(createdProduct);
		}
		[HttpGet("get-products-sales-report")]
		public async Task<IActionResult> GetProductSalesReport([FromQuery] int year, [FromQuery] int month, [FromQuery] int topN = 10)
		{
			if (year <= 0 || month <= 0 || month > 12)
			{
				return BadRequest("Geçerli bir yıl ve ay belirtmelisiniz.");
			}

			var report = await _productService.GetProductSalesReportAsync(year, month, topN);

			return Ok(report);
		}


		[HttpGet("get-all-products-pagination")]
		public async Task<ActionResult<PaginatedListDto<ProductDto>>> GetAllProductsPagination([FromQuery] PaginationRequest paginationRequest)
		{
			var products = await _productService.GetAllProductsPaginationAsync(paginationRequest);
			return Ok(products);
		}

		[HttpGet("get-all-products")]
		public async Task<IActionResult> GetAllProducts()
		{
			var products = await _productService.GetAllProductsAsync();
			return Ok(products);
		}

		[HttpGet("get-all-products-by-date")]
		public async Task<IActionResult> GetAllProductsByDate([FromQuery] string companyId, [FromQuery] DateTime startDate,DateTime endDate)
		{
			var products = await _productService.GetProductsByDateAsync(companyId, startDate,endDate);

			return Ok(products);
		}

		[HttpGet("get-product{id}")]
		public async Task<IActionResult> GetProductById(string id)
		{
			var product = await _productService.GetProductByIdAsync(id);
			if (product == null)
				return NotFound($"Product with ID {id} not found.");
			return Ok(product);
		}

		[HttpPut("update-product/{id}")]
		public async Task<IActionResult> UpdateProduct(string id, [FromBody] ProductDto productDto)
		{
			var updatedProduct = await _productService.UpdateProductAsync(id, productDto);
			return Ok(updatedProduct);
		}

		[HttpDelete("delete-product/{id}")]
		public async Task<IActionResult> DeleteProduct(string id)
		{
			var result = await _productService.DeleteProductAsync(id);
			if (!result)
				return NotFound($"Product with ID {id} not found.");
			return NoContent();
		}

		[HttpGet("category/{categoryName}")]
		public async Task<IActionResult> GetProductsByCategoryName(string categoryName,string companyId)
		{
			var products = await _productService.GetProductsByCategoryNameAsync(categoryName,companyId);

			if (products == null || !products.Any())
				return NotFound("No products found for the specified category.");

			return Ok(products);
		}


		[HttpGet("company/{companyId}")]
		public async Task<IActionResult> GetProductsByCompanyId(string companyId)
		{
			var products = await _productService.GetProductsByCompanyId(companyId);

			if (products == null || !products.Any())
				return NotFound("No products found for the specified category.");

			return Ok(products);
		}
	}
}
