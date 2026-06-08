namespace ProjektInzynierski.Models
{
	public class Wynik
	{
		public int Id { get; set; }
		public int PunktyGospodarz { get; set; }
		public int PunktyGość { get; set; }
		public int MeczId { get; set; }
		public Mecz Mecz { get; set; } = null!;
	}
}
