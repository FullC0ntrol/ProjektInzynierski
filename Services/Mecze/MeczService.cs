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

			var meczeIds = turniej.Mecze.Select(m => m.Id).ToList();
			var wynikiDoUsuniecia = db.Wyniki.Where(w => meczeIds.Contains(w.MeczId)).ToList();
			db.Wyniki.RemoveRange(wynikiDoUsuniecia);
			db.Mecze.RemoveRange(turniej.Mecze);
			db.SaveChanges();

			var sedziowie = db.Sędziowie.ToList();
			var boiska = db.Boiska.ToList();
			var druzyny = turniej.Drużyny.ToList();

			if (druzyny.Count % 2 != 0)
			{
				druzyny.Add(null!);
			}

			var liczbaDruzyn = druzyny.Count;
			var liczbaRund = liczbaDruzyn - 1;
			var meczeWRundzie = liczbaDruzyn / 2;
			var dataMeczu = turniej.Data;
			var sedziaIdx = 0;
			var boiskoIdx = 0;

			for (var runda = 0; runda < liczbaRund; runda++)
			{
				for (var meczIdx = 0; meczIdx < meczeWRundzie; meczIdx++)
				{
					var gospodarzIdx = (runda + meczIdx) % (liczbaDruzyn - 1);
					var goscIdx = (liczbaDruzyn - 1 - meczIdx + runda) % (liczbaDruzyn - 1);

					if (meczIdx == 0)
					{
						gospodarzIdx = liczbaDruzyn - 1;
					}

					var gospodarz = druzyny[gospodarzIdx];
					var gosc = druzyny[goscIdx];

					if (gospodarz == null || gosc == null)
					{
						continue;
					}

					if (gospodarz.Id == gosc.Id)
					{
						throw new InvalidOperationException("Mecz musi mieć dwie różne drużyny.");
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
				}

				dataMeczu = dataMeczu.AddHours(2);
			}

			turniej.Status = "W trakcie";
			db.SaveChanges();
		}
	}
}
