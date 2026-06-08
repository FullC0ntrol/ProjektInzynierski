using System;
using System.Linq;
using System.Windows.Forms;
using ProjektInzynierski.Data;
using ProjektInzynierski.Models;
using ProjektInzynierski.Views;

namespace ProjektInzynierski
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			ApplicationConfiguration.Initialize();

			using (var db = new AppDbContext())
			{
				db.Database.EnsureCreated();
				System.Diagnostics.Debug.WriteLine(" DB READY (EnsureCreated)");

				if (!db.Turnieje.Any())
				{
					System.Diagnostics.Debug.WriteLine("Baza jest pusta. Generowanie danych testowych...");

					var d1 = new Drużyna { Nazwa = "FC Barcelona" };
					var d2 = new Drużyna { Nazwa = "Real Madryt" };
					var d3 = new Drużyna { Nazwa = "Bayern Monachium" };
					var d4 = new Drużyna { Nazwa = "Liverpool FC" };

					var testowyTurniej = new Turniej
					{
						Nazwa = "Wiosenny Turniej Amatorów 2026",
						Dyscyplina = "Piłka Nożna",
						Data = DateTime.Now.AddDays(7),
						Lokalizacja = "Stadion Miejski",
						Status = "Planowany",
						Drużyny = new System.Collections.Generic.List<Drużyna> { d1, d2, d3, d4 }
					};

					db.Turnieje.Add(testowyTurniej);
					db.SaveChanges();

					System.Diagnostics.Debug.WriteLine("Dodano testowy turniej oraz 4 drużyny!");
				}

				if (!db.Sędziowie.Any())
				{
					db.Sędziowie.AddRange(
						new Sędzia { Imie = "Jan", Nazwisko = "Kowalski" },
						new Sędzia { Imie = "Anna", Nazwisko = "Nowak" });
					db.SaveChanges();
				}

				if (!db.Boiska.Any())
				{
					db.Boiska.AddRange(
						new Boisko { Nazwa = "Boisko A", Lokalizacja = "Stadion Miejski" },
						new Boisko { Nazwa = "Boisko B", Lokalizacja = "Hala Sportowa" });
					db.SaveChanges();
				}
			}

			Application.Run(new FormMenuGlowne());
		}
	}
}
