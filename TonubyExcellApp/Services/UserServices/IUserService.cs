using TonubyExcellApp.Models.DTOs.MoneyStorage;
using TonubyExcellApp.Models.DTOs.User;

namespace TonubyExcellApp.Services.UserServices
{
	public interface IUserService
	{
		Task<List<MoneyStorageDto>> Get(string companyId);
		Task<(double TotalCategoryBalance, double TotalMoneyStorageBalance, double Discrepancy)> Analyze(string companyId, List<MoneyStorageDto> moneyStorages);
	}
}
