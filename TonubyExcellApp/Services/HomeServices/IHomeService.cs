namespace TonubyExcellApp.Services.HomeServices
{
	public interface IHomeService
	{
		Task<decimal?> GetTotalIncomeAsync(DateTime startDate, DateTime endDate);
		Task<decimal?> GetTotalExpenseAsync(DateTime startDate, DateTime endDate);
	}
}
