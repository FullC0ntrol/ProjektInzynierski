using System;
using System.ComponentModel.DataAnnotations;

namespace ProjektInzynierski.Models
{
	public class Mecz
	{
		[Key]
		public int Id { get; set; }
		public DateTime Data { get; set; }
		public string Status { get; set; } = "Zaplanowany";

		public int TurniejId { get; set; }
		public Turniej? Turniej { get; set; }

		public int GospodarzId { get; set; }
		public Drużyna Gospodarz { get; set; } = null!;

		public int GoscId { get; set; }
		public Drużyna Gość { get; set; } = null!;

		public Wynik? Wynik { get; set; }
		public int? BoiskoId { get; set; }
		public Boisko? Boisko { get; set; }
		public int? SedziaId { get; set; }
		public Sędzia? Sędzia { get; set; }
	}
}
