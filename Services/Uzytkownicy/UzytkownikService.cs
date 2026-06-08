namespace ProjektInzynierski.Services.Uzytkownicy
{
	public enum RolaUzytkownika
	{
		Organizator,
		Sędzia,
		Trener,
		Użytkownik
	}

	public class UzytkownikService
	{
		public IReadOnlyList<RolaUzytkownika> PobierzRole()
		{
			return Enum.GetValues<RolaUzytkownika>();
		}
	}
}
