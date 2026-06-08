using Microsoft.EntityFrameworkCore;
using ProjektInzynierski.Data;
using ProjektInzynierski.Models;
using ProjektInzynierski.Services;

namespace ProjektInzynierski.Services.Wyniki
{
	public class WynikService
	{
		public void ZapiszWynik(int meczId, int punktyGospodarz, int punktyGosc)
		{
			if (punktyGospodarz < 0 || punktyGosc < 0)
			{
				throw new ArgumentException("Punkty nie mogą być ujemne.");
			}

			using var db = new AppDbContext();
			var mecz = db.Mecze
				.Include(m => m.Wynik)
				.FirstOrDefault(m => m.Id == meczId)
				?? throw new InvalidOperationException("Nie znaleziono meczu.");

			if (mecz.GospodarzId == mecz.GoscId)
			{
				throw new InvalidOperationException("W meczu muszą brać udział dwie różne drużyny.");
			}

			if (mecz.Wynik == null)
			{
				mecz.Wynik = new Wynik { MeczId = mecz.Id };
				db.Wyniki.Add(mecz.Wynik);
			}

			mecz.Wynik.PunktyGospodarz = punktyGospodarz;
			mecz.Wynik.PunktyGość = punktyGosc;
			mecz.Status = "Zakończony";
			db.SaveChanges();
		}

		public List<WierszTabeli> PobierzKlasyfikacje(int turniejId)
		{
			using var db = new AppDbContext();
			var turniej = db.Turnieje
				.Include(t => t.Drużyny)
				.Include(t => t.Mecze)
				.ThenInclude(m => m.Gospodarz)
				.Include(t => t.Mecze)
				.ThenInclude(m => m.Gość)
				.Include(t => t.Mecze)
				.ThenInclude(m => m.Wynik)
				.FirstOrDefault(t => t.Id == turniejId)
				?? throw new InvalidOperationException("Nie znaleziono turnieju.");

			return new KlasyfikacjaService().GenerujTabeleTurnieju(turniej);
		}
	}
}
