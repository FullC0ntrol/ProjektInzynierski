using System;
using System.Collections.Generic;
using System.Linq;
using ProjektInzynierski.Data;
using ProjektInzynierski.Models;

namespace ProjektInzynierski.Services
{
	public class HarmonogramService
	{
		public void GenerujHarmonogramLigowy(Turniej turniej)
		{
			if (turniej.Drużyny == null || turniej.Drużyny.Count < 2)
			{
				throw new InvalidOperationException("Do wygenerowania harmonogramu potrzebne są minimum 2 drużyny.");
			}

			List<Drużyna?> listaDruzyn = new List<Drużyna?>(turniej.Drużyny);

			if (listaDruzyn.Count % 2 != 0)
			{
				listaDruzyn.Add(null);
			}

			int liczbaDruzyn = listaDruzyn.Count;
			int liczbaRund = liczbaDruzyn - 1;
			int meczeWRundzie = liczbaDruzyn / 2;

			turniej.Mecze.Clear();

			List<Sędzia> sedziowie;
			List<Boisko> boiska;
			using (var db = new AppDbContext())
			{
				sedziowie = db.Sędziowie.ToList();
				boiska = db.Boiska.ToList();
			}

			DateTime dataMeczu = turniej.Data;
			int sedziaIdx = 0;
			int boiskoIdx = 0;

			for (int runda = 0; runda < liczbaRund; runda++)
			{
				for (int meczIdx = 0; meczIdx < meczeWRundzie; meczIdx++)
				{
					int gospodarzIdx = (runda + meczIdx) % (liczbaDruzyn - 1);
					int goscIdx = (liczbaDruzyn - 1 - meczIdx + runda) % (liczbaDruzyn - 1);

					if (meczIdx == 0)
					{
						gospodarzIdx = liczbaDruzyn - 1;
					}

					Drużyna? gosp = listaDruzyn[gospodarzIdx];
					Drużyna? gosc = listaDruzyn[goscIdx];

					if (gosp != null && gosc != null)
					{
						Mecz nowyMecz = new Mecz
						{
							GospodarzId = gosp.Id,
							Gospodarz = gosp,
							GoscId = gosc.Id,
							Gość = gosc,
							Data = dataMeczu,
							Status = "Zaplanowany"
						};

						if (sedziowie.Count > 0)
						{
							var s = sedziowie[sedziaIdx % sedziowie.Count];
							nowyMecz.SedziaId = s.Id;
							nowyMecz.Sędzia = s;
							sedziaIdx++;
						}

						if (boiska.Count > 0)
						{
							var b = boiska[boiskoIdx % boiska.Count];
							nowyMecz.BoiskoId = b.Id;
							nowyMecz.Boisko = b;
							boiskoIdx++;
						}

						turniej.Mecze.Add(nowyMecz);
					}
				}

				dataMeczu = dataMeczu.AddHours(2);
			}

			turniej.Status = "W trakcie";
		}
	}
}
