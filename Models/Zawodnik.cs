namespace ProjektInzynierski.Models
{
	public class Zawodnik
	{
		public int Id { get; set; }
		public string Imie { get; set; } = string.Empty;
		public string Nazwisko { get; set; } = string.Empty;
		public int DruzynaId { get; set; }
		public Drużyna Drużyna { get; set; } = null!;
	}
}
