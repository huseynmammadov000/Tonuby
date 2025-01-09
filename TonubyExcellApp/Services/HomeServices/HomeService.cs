using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Data;

namespace TonubyExcellApp.Services.HomeServices
{
	public class HomeService:IHomeService
	{
		private readonly AppDbContext _context;

		public HomeService(AppDbContext context)
		{
			_context = context;
		}

		public async Task<decimal?> GetTotalIncomeAsync(DateTime startDate, DateTime endDate)
		{
			var datas =  await _context.Checkouts
				.Where(c => c.DateTime >= startDate && c.DateTime <= endDate)
				.SumAsync(c => c.Gain); 

			return datas;
		}

		public async Task<decimal?> GetTotalExpenseAsync(DateTime startDate, DateTime endDate)
		{
			var datas =  await _context.Checkouts
				.Where(c => c.DateTime >= startDate && c.DateTime <= endDate)
				.SumAsync(c => c.Expense);

			return datas;
		}
	}
}
