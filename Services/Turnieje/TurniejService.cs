using Microsoft.EntityFrameworkCore;
using ProjektInzynierski.Data;
using ProjektInzynierski.Models;

namespace ProjektInzynierski.Services.Turnieje
{
	public class TurniejService
	{
		public List<Turniej> PobierzTurnieje()
		{
			using var db = new AppDbContext();
			return db.Turnieje
				.Include(t => t.Drużyny)
				.Include(t => t.Mecze)
				.OrderByDescending(t => t.Data)
				.ToList();
		}

		public Turniej UtworzTurniej(string nazwa, string dyscyplina, DateTime data, string lokalizacja)
		{
			if (string.IsNullOrWhiteSpace(nazwa))
			{
				throw new ArgumentException("Nazwa turnieju jest wymagana.");
			}

			if (string.IsNullOrWhiteSpace(dyscyplina))
			{
				throw new ArgumentException("Dyscyplina jest wymagana.");
			}

			using var db = new AppDbContext();
			var turniej = new Turniej
			{
				Nazwa = nazwa.Trim(),
				Dyscyplina = dyscyplina.Trim(),
				Data = data,
				Lokalizacja = lokalizacja.Trim(),
				Status = "Planowany"
			};

			db.Turnieje.Add(turniej);
			db.SaveChanges();
			return turniej;
		}
	}
}
