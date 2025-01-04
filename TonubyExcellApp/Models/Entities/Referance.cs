namespace TonubyExcellApp.Models.Entities
{
	public class Referance:BaseEntity
	{
		public string ReferanceName { get; set; }

		public ICollection<Customer>? Customers { get; set; }
	}
}
