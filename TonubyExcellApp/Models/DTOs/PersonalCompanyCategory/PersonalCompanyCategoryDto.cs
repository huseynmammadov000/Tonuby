using TonubyExcellApp.Models.DTOs.Category;

namespace TonubyExcellApp.Models.DTOs.PersonalCompanyCategory
{
	public class PersonalCompanyCategoryDto
	{
		public string? Id { get; set; } // Kategori ID
		public string PersonalCompanyCategoryName { get; set; } // Kategori adı
		public decimal? PersonalCompanyCategoryGain { get; set; } = 0; // Gelir
		public decimal? PersonalCompanyCategoryExpense { get; set; } = 0; // Gider
		public string? CompanyId { get; set; } // Şirkete referans
		public string? CompanyName { get; set; } // Şirket adı
		public decimal? Total => (PersonalCompanyCategoryGain ?? 0) - (PersonalCompanyCategoryExpense ?? 0); // Toplam kar/zarar
		public List<DailySalesDto>? DailySales { get; set; } // Günlük satışlar

		// Yeni Parametreler
		public string? Description { get; set; } // Kategori açıklaması
		public DateTime? CreatedDate { get; set; } // Kategori oluşt
	}
}
