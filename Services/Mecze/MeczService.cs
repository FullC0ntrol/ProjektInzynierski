using Microsoft.EntityFrameworkCore;
using ProjektInzynierski.Data;
using ProjektInzynierski.Models;

namespace ProjektInzynierski.Services.Mecze
{
	public class MeczService
	{
		public List<Mecz> PobierzMeczeTurnieju(int turniejId)
		{
			using var db = new AppDbContext();
			return db.Mecze
				.Include(m => m.Gospodarz)
				.Include(m => m.Gość)
				.Include(m => m.Wynik)
				.Include(m => m.Sędzia)
				.Include(m => m.Boisko)
				.Where(m => m.TurniejId == turniejId)
				.OrderBy(m => m.Data)
				.ToList();
		}

		public List<Mecz> PobierzWszystkieMecze()
		{
			using var db = new AppDbContext();
			return db.Mecze
				.Include(m => m.Turniej)
				.Include(m => m.Gospodarz)
				.Include(m => m.Gość)
				.Include(m => m.Wynik)
				.OrderBy(m => m.Data)
				.ToList();
		}

		/// <summary>
		/// Generuje harmonogram metodą Round-Robin (system kołowy / tabele Bergera).
		/// Każda drużyna gra z każdą dokładnie raz.
		/// Przy nieparzystej liczbie drużyn — jedna drużyna w każdej rundzie pauzuje.
		/// </summary>
		public void GenerujHarmonogram(int turniejId)
		{
			using var db = new AppDbContext();
			var turniej = db.Turnieje
				.Include(t => t.Drużyny)
				.Include(t => t.Mecze)
				.FirstOrDefault(t => t.Id == turniejId)
				?? throw new InvalidOperationException("Nie znaleziono turnieju.");

			if (turniej.Drużyny.Count < 2)
			{
				throw new InvalidOperationException("Do wygenerowania harmonogramu potrzebne są minimum 2 drużyny.");
			}

			// Usuń istniejące wyniki i mecze
			var meczeIds = turniej.Mecze.Select(m => m.Id).ToList();
			var wynikiDoUsuniecia = db.Wyniki.Where(w => meczeIds.Contains(w.MeczId)).ToList();
			db.Wyniki.RemoveRange(wynikiDoUsuniecia);
			db.Mecze.RemoveRange(turniej.Mecze);
			db.SaveChanges();

			var sedziowie = db.Sędziowie.ToList();
			var boiska = db.Boiska.ToList();
			var druzyny = turniej.Drużyny.ToList();

			// Algorytm Round-Robin:
			// Ustalamy listę "ruchomych" drużyn (wszystkie oprócz ostatniej, która jest "zakotwiczona").
			// W każdej rundzie rotujemy ruchome drużyny, tworząc unikalne pary.
			var n = druzyny.Count;
			bool nieparzysty = n % 2 != 0;

			// Przy nieparzystej liczbie — dodajemy "wolny los" (null)
			var lista = new List<Drużyna?>(druzyny);
			if (nieparzysty)
			{
				lista.Add(null); // wolny los (bye)
				n = lista.Count;
			}

			var liczbaRund = n - 1;
			var meczeWRundzie = n / 2;
			var dataMeczu = turniej.Data;
			var sedziaIdx = 0;
			var boiskoIdx = 0;

			for (var runda = 0; runda < liczbaRund; runda++)
			{
				for (var i = 0; i < meczeWRundzie; i++)
				{
					int home, away;
					if (i == 0)
					{
						// Pierwsza para: zakotwiczona drużyna (ostatnia) vs. ruchoma
						home = n - 1;
						away = runda % (n - 1);
					}
					else
					{
						// Pozostałe pary: lustrzane mapowanie z ruchomej listy
						home = (runda + i) % (n - 1);
						away = (runda + n - 1 - i) % (n - 1);
					}

					var gospodarz = lista[home];
					var gosc = lista[away];

					// Pomiń mecz z wolnym losem (bye)
					if (gospodarz == null || gosc == null)
					{
						continue;
					}

					// Zabezpieczenie przed samomeczem (nie powinno wystąpić, ale na wszelki wypadek)
					if (gospodarz.Id == gosc.Id)
					{
						continue;
					}

					var mecz = new Mecz
					{
						TurniejId = turniej.Id,
						GospodarzId = gospodarz.Id,
						GoscId = gosc.Id,
						Data = dataMeczu,
						Status = "Zaplanowany"
					};

					if (sedziowie.Count > 0)
					{
						mecz.SedziaId = sedziowie[sedziaIdx++ % sedziowie.Count].Id;
					}

					if (boiska.Count > 0)
					{
						mecz.BoiskoId = boiska[boiskoIdx++ % boiska.Count].Id;
					}

					db.Mecze.Add(mecz);
					dataMeczu = dataMeczu.AddHours(2);
				}
			}

			turniej.Status = "W trakcie";
			db.SaveChanges();
		}
	}
}
