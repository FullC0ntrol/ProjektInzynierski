using System.Collections.Generic;

namespace ProjektInzynierski.Models
{
	public class Drużyna
	{
		public int Id { get; set; }
		public string Nazwa { get; set; } = string.Empty;
		public List<Zawodnik> Zawodnicy { get; set; } = new List<Zawodnik>();
		public List<Turniej> Turnieje { get; set; } = new List<Turniej>();
	}
}
