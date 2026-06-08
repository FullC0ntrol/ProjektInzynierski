using Microsoft.EntityFrameworkCore;
using ProjektInzynierski.Data;
using ProjektInzynierski.Models;

namespace ProjektInzynierski.Services.Druzyny
{
	public class DruzynaService
	{
		public List<Drużyna> PobierzDruzynyTurnieju(int turniejId)
		{
			using var db = new AppDbContext();
			var turniej = db.Turnieje
				.Include(t => t.Drużyny)
				.ThenInclude(d => d.Zawodnicy)
				.FirstOrDefault(t => t.Id == turniejId);

			return turniej?.Drużyny.OrderBy(d => d.Nazwa).ToList() ?? new List<Drużyna>();
		}

		public Drużyna DodajDruzyneDoTurnieju(int turniejId, string nazwa)
		{
			if (string.IsNullOrWhiteSpace(nazwa))
			{
				throw new ArgumentException("Nazwa drużyny jest wymagana.");
			}

			using var db = new AppDbContext();
			var turniej = db.Turnieje
				.Include(t => t.Drużyny)
				.FirstOrDefault(t => t.Id == turniejId)
				?? throw new InvalidOperationException("Nie znaleziono turnieju.");

			if (turniej.Drużyny.Any(d => d.Nazwa.ToLower() == nazwa.Trim().ToLower()))
			{
				throw new InvalidOperationException("Ta drużyna jest już przypisana do turnieju.");
			}

			var druzyna = new Drużyna { Nazwa = nazwa.Trim() };
			turniej.Drużyny.Add(druzyna);
			db.SaveChanges();
			return druzyna;
		}

		public Zawodnik DodajZawodnika(int druzynaId, string imie, string nazwisko)
		{
			if (string.IsNullOrWhiteSpace(imie) || string.IsNullOrWhiteSpace(nazwisko))
			{
				throw new ArgumentException("Imię i nazwisko zawodnika są wymagane.");
			}

			using var db = new AppDbContext();
			var druzyna = db.Drużyny
				.Include(d => d.Zawodnicy)
				.FirstOrDefault(d => d.Id == druzynaId)
				?? throw new InvalidOperationException("Nie znaleziono drużyny.");

			if (druzyna.Zawodnicy.Any(z =>
				z.Imie.ToLower() == imie.Trim().ToLower()
				&& z.Nazwisko.ToLower() == nazwisko.Trim().ToLower()))
			{
				throw new InvalidOperationException("Ten zawodnik jest już w drużynie.");
			}

			var zawodnik = new Zawodnik
			{
				Imie = imie.Trim(),
				Nazwisko = nazwisko.Trim(),
				Drużyna = druzyna
			};

			druzyna.Zawodnicy.Add(zawodnik);
			db.SaveChanges();
			return zawodnik;
		}
	}
}
