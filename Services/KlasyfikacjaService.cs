using System.Collections.Generic;
using System.Linq;
using ProjektInzynierski.Models;

namespace ProjektInzynierski.Services
{
	public class WierszTabeli
	{
		public string NazwaDrużyny { get; set; } = string.Empty;
		public int Mecze { get; set; }
		public int Wygrane { get; set; }
		public int Remisy { get; set; }
		public int Przegrane { get; set; }
		public int Punkty { get; set; }
	}

	public class KlasyfikacjaService
	{
		public List<WierszTabeli> GenerujTabeleTurnieju(Turniej turniej)
		{
			var tabela = turniej.Drużyny.ToDictionary(
				d => d.Nazwa,
				d => new WierszTabeli { NazwaDrużyny = d.Nazwa }
			);

			foreach (var mecz in turniej.Mecze)
			{
				if (mecz.Status == "Zakończony" && mecz.Wynik != null)
				{
					if (mecz.Gospodarz == null || mecz.Gość == null)
					{
						continue;
					}

					if (!tabela.ContainsKey(mecz.Gospodarz.Nazwa) || !tabela.ContainsKey(mecz.Gość.Nazwa))
					{
						continue;
					}

					var gospStats = tabela[mecz.Gospodarz.Nazwa];
					var goscStats = tabela[mecz.Gość.Nazwa];

					gospStats.Mecze++;
					goscStats.Mecze++;

					if (mecz.Wynik.PunktyGospodarz > mecz.Wynik.PunktyGość)
					{
						gospStats.Wygrane++;
						gospStats.Punkty += 3;
						goscStats.Przegrane++;
					}
					else if (mecz.Wynik.PunktyGospodarz < mecz.Wynik.PunktyGość)
					{
						goscStats.Wygrane++;
						goscStats.Punkty += 3;
						gospStats.Przegrane++;
					}
					else
					{
						gospStats.Remisy++;
						gospStats.Punkty += 1;
						goscStats.Remisy++;
						goscStats.Punkty += 1;
					}
				}
			}

			return tabela.Values.OrderByDescending(w => w.Punkty).ToList();
		}
	}
}
