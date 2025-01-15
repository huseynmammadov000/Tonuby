namespace TonubyExcellApp.Models.Entities
{
	public class DailySales:BaseEntity
	{
		public DateTime Date { get; set; } // Gün bazlı tarih
		public int SalesCount { get; set; }
		public double TotalGain { get; set; } // Günlük toplam gelir
		public double TotalExpense { get; set; } // Günlük toplam gider
		public string PersonalCompanyCategoryId { get; set; }
		public PersonalCompanyCategory PersonalCompanyCategory { get; set; }
	}
}
