namespace TonubyExcellApp.Models.Entities
{
	public class DailySales:BaseEntity
	{
		public int Year { get; set; }
		public int Month { get; set; }
		public int Day { get; set; }
		public int SalesCount { get; set; }
		public string PersonalCompanyCategoryId { get; set; }
		public PersonalCompanyCategory PersonalCompanyCategory { get; set; }
	}
}
