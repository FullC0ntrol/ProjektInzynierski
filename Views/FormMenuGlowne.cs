using System;
using System.Drawing;
using System.Windows.Forms;
using ProjektInzynierski.Models;
using ProjektInzynierski.Services.Mecze;
using ProjektInzynierski.Services.Turnieje;

namespace ProjektInzynierski.Views
{
	public class FormMenuGlowne : Form
	{
		private readonly TurniejService _turniejService = new TurniejService();
		private readonly MeczService _meczService = new MeczService();
		private readonly ComboBox _turniejeComboBox = new ComboBox();
		private readonly Label _statsLabel = new Label();

		public FormMenuGlowne()
		{
			Text = "ArenaManager - System Organizacji Turniejów";
			StartPosition = FormStartPosition.CenterScreen;
			Size = new Size(800, 520);
			MinimumSize = new Size(800, 520);

			// --- BANER GŁÓWNY ---
			var banerPanel = new Panel
			{
				Dock = DockStyle.Top,
				Height = 90,
				BackColor = Color.FromArgb(24, 24, 28)
			};

			var naglowek = new Label
			{
				Text = "ArenaManager 🏆",
				Tag = "Header",
				Location = new Point(24, 16),
				AutoSize = true
			};

			var opis = new Label
			{
				Text = "Profesjonalne zarządzanie rozgrywkami, drużynami i sędziowaniem",
				Tag = "Secondary",
				Location = new Point(28, 52),
				AutoSize = true
			};

			var autorLabel = new Label
			{
				Text = "Autor: Maciej Strączek",
				Tag = "Secondary",
				Location = new Point(620, 20),
				Anchor = AnchorStyles.Top | AnchorStyles.Right,
				AutoSize = true
			};

			banerPanel.Controls.AddRange(new Control[] { naglowek, opis, autorLabel });

			// --- KONTENER GŁÓWNY ---
			var glownyPanel = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				ColumnCount = 2,
				RowCount = 1,
				Padding = new Padding(12),
				BackColor = Theme.BackColor
			};
			glownyPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
			glownyPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

			// --- LEWY PANEL: WYBÓR TURNIEJU ---
			var lewyKarta = new Panel
			{
				Dock = DockStyle.Fill,
				Tag = "Card",
				Padding = new Padding(16),
				Margin = new Padding(8)
			};

			var lewyNaglowek = new Label
			{
				Text = "Wybór Turnieju",
				Tag = "SubHeader",
				Location = new Point(16, 16),
				AutoSize = true
			};

			var lewyOpis = new Label
			{
				Text = "Wybierz turniej z listy, aby zarządzać jego strukturą:",
				Tag = "Secondary",
				Location = new Point(16, 44),
				AutoSize = true
			};

			_turniejeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			_turniejeComboBox.Location = new Point(16, 76);
			_turniejeComboBox.Width = 320;
			_turniejeComboBox.DisplayMember = "Nazwa";
			_turniejeComboBox.ValueMember = "Id";
			_turniejeComboBox.SelectedIndexChanged += (_, _) => AktualizujStatystyki();

			var przyciskOdswiez = StworzPrzycisk("Odśwież listę", 16, 116, 150, (_, _) => ZaladujTurnieje(), "Secondary");

			// Panel statystyk
			var statsGroupBox = new GroupBox
			{
				Text = " Informacje o turnieju ",
				Location = new Point(16, 170),
				Size = new Size(320, 180),
				FlatStyle = FlatStyle.Flat
			};

			_statsLabel.Location = new Point(16, 32);
			_statsLabel.Size = new Size(288, 130);
			_statsLabel.Font = Theme.RegularFont;
			_statsLabel.ForeColor = Theme.ForeColor;
			statsGroupBox.Controls.Add(_statsLabel);

			lewyKarta.Controls.AddRange(new Control[]
			{
				lewyNaglowek,
				lewyOpis,
				_turniejeComboBox,
				przyciskOdswiez,
				statsGroupBox
			});
			glownyPanel.Controls.Add(lewyKarta, 0, 0);

			// --- PRAWY PANEL: AKCJE ---
			var prawyKarta = new Panel
			{
				Dock = DockStyle.Fill,
				Tag = "Card",
				Padding = new Padding(16),
				Margin = new Padding(8)
			};

			var prawyNaglowek = new Label
			{
				Text = "Panel Zarządzania",
				Tag = "SubHeader",
				Location = new Point(16, 16),
				AutoSize = true
			};

			var prawyOpis = new Label
			{
				Text = "Wybierz akcję dla zaznaczonego turnieju:",
				Tag = "Secondary",
				Location = new Point(16, 44),
				AutoSize = true
			};

			var przyciskDruzyny = StworzPrzycisk("👥 Drużyny i zawodnicy", 16, 80, 320, (_, _) => OtworzRejestracjeDruzyn(), "Default");
			var przyciskHarmonogram = StworzPrzycisk("📅 Generuj harmonogram", 16, 140, 320, (_, _) => GenerujHarmonogram(), "Default");
			var przyciskSedzia = StworzPrzycisk("⚖️ Panel sędziego", 16, 200, 320, (_, _) => OtworzPanelSedziego(), "Default");
			var przyciskTabela = StworzPrzycisk("📊 Tabela wyników", 16, 260, 320, (_, _) => OtworzTabeleKlasyfikacji(), "Primary");

			prawyKarta.Controls.AddRange(new Control[]
			{
				prawyNaglowek,
				prawyOpis,
				przyciskDruzyny,
				przyciskHarmonogram,
				przyciskSedzia,
				przyciskTabela
			});
			glownyPanel.Controls.Add(prawyKarta, 1, 0);

			// WinForms z-order: Fill must be added BEFORE Top so it doesn't cover it
			Controls.Add(glownyPanel);
			Controls.Add(banerPanel);

			// Uruchomienie motywu i ładowanie
			Theme.ApplyTheme(this);
			ZaladujTurnieje();
		}

		private Button StworzPrzycisk(string tekst, int x, int y, int szerokosc, EventHandler akcja, string tag)
		{
			var przycisk = new Button
			{
				Text = tekst,
				Location = new Point(x, y),
				Size = new Size(szerokosc, 44),
				Tag = tag
			};
			przycisk.Click += akcja;
			return przycisk;
		}

		private void ZaladujTurnieje()
		{
			var turnieje = _turniejService.PobierzTurnieje();
			_turniejeComboBox.DataSource = turnieje;
			AktualizujStatystyki();
		}

		private void AktualizujStatystyki()
		{
			if (_turniejeComboBox.SelectedItem is Turniej turniej)
			{
				_statsLabel.Text = $"🏆 Nazwa: {turniej.Nazwa}\n" +
				                   $"🏃 Dyscyplina: {turniej.Dyscyplina}\n" +
				                   $"📍 Lokalizacja: {turniej.Lokalizacja}\n" +
				                   $"📅 Data: {turniej.Data:g}\n" +
				                   $"⚡ Status: {turniej.Status}\n" +
				                   $"👥 Zespoły: {turniej.Drużyny?.Count ?? 0}\n" +
				                   $"⚽ Rozegrane mecze: {turniej.Mecze?.Count ?? 0}";
			}
			else
			{
				_statsLabel.Text = "Brak dostępnych turniejów. Dodaj nowy turniej w sekcji Drużyny i zawodnicy.";
			}
		}

		private void Otworz(Form form)
		{
			form.ShowDialog(this);
			ZaladujTurnieje();
		}

		private int? GetSelectedTurniejId()
		{
			if (_turniejeComboBox.SelectedValue is int id)
			{
				return id;
			}
			if (_turniejeComboBox.SelectedItem is Turniej turniej)
			{
				return turniej.Id;
			}
			return null;
		}

		private void OtworzRejestracjeDruzyn()
		{
			int? turniejId = GetSelectedTurniejId();
			Otworz(new FormRejestracjaDruzyn(turniejId));
		}

		private void OtworzPanelSedziego()
		{
			int? turniejId = GetSelectedTurniejId();
			Otworz(new FormPanelSedziego(turniejId));
		}

		private void OtworzTabeleKlasyfikacji()
		{
			int? turniejId = GetSelectedTurniejId();
			Otworz(new FormTabelaKlasyfikacji(turniejId));
		}

		private void GenerujHarmonogram()
		{
			var turniejId = GetSelectedTurniejId();
			if (!turniejId.HasValue)
			{
				MessageBox.Show("Najpierw wybierz turniej.", "Wskazówka", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			var potwierdzenie = MessageBox.Show(
				"Wygenerowanie nowego harmonogramu usunie wszystkie dotychczasowe mecze oraz ich wyniki dla tego turnieju. Czy chcesz kontynuować?",
				"Potwierdzenie generowania",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Warning);

			if (potwierdzenie != DialogResult.Yes)
			{
				return;
			}

			try
			{
				_meczService.GenerujHarmonogram(turniejId.Value);
				MessageBox.Show("Harmonogram został wygenerowany pomyślnie.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
				ZaladujTurnieje();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Błąd generowania harmonogramu", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
