using System;
using System.Drawing;
using System.Windows.Forms;
using ProjektInzynierski.Models;
using ProjektInzynierski.Services.Druzyny;
using ProjektInzynierski.Services.Turnieje;

namespace ProjektInzynierski.Views
{
	public class FormRejestracjaDruzyn : Form
	{
		private readonly TurniejService _turniejService = new TurniejService();
		private readonly DruzynaService _druzynaService = new DruzynaService();
		private readonly ComboBox _turniejeComboBox = new ComboBox();
		private readonly ListBox _druzynyListBox = new ListBox();
		private readonly TextBox _nazwaTurniejuTextBox = new TextBox();
		private readonly ComboBox _dyscyplinaComboBox = new ComboBox();
		private readonly TextBox _lokalizacjaTextBox = new TextBox();
		private readonly DateTimePicker _dataPicker = new DateTimePicker();
		private readonly TextBox _nazwaDruzynyTextBox = new TextBox();
		private readonly TextBox _imieTextBox = new TextBox();
		private readonly TextBox _nazwiskoTextBox = new TextBox();

		public FormRejestracjaDruzyn(int? wybranyTurniejId = null)
		{
			Text = "Kreator Turniejów i Drużyn";
			StartPosition = FormStartPosition.CenterParent;
			Size = new Size(880, 620);
			MinimumSize = new Size(880, 620);

			// --- BANER ---
			var banerPanel = new Panel
			{
				Dock = DockStyle.Top,
				Height = 70,
				BackColor = Color.FromArgb(24, 24, 28)
			};

			var naglowek = new Label
			{
				Text = "Zarządzanie Turniejami, Drużynami i Kadrami 📋",
				Tag = "SubHeader",
				Location = new Point(24, 20),
				AutoSize = true
			};

			var autorLabel = new Label
			{
				Text = "Autor: Maciej Strączek",
				Tag = "Secondary",
				Location = new Point(660, 24),
				Anchor = AnchorStyles.Top | AnchorStyles.Right,
				AutoSize = true
			};
			banerPanel.Controls.AddRange(new Control[] { naglowek, autorLabel });

			// --- PANEL GŁÓWNY ---
			var glownyPanel = new TableLayoutPanel
			{
				Dock = DockStyle.Fill,
				ColumnCount = 2,
				RowCount = 1,
				Padding = new Padding(12),
				BackColor = Theme.BackColor
			};
			glownyPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
			glownyPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));

			// --- LEWA KARTA: NOWY TURNIEJ ---
			var lewaKarta = new Panel
			{
				Dock = DockStyle.Fill,
				Tag = "Card",
				Padding = new Padding(16),
				Margin = new Padding(8)
			};

			var lewyNaglowek = new Label
			{
				Text = "Dodaj Nowy Turniej",
				Tag = "SubHeader",
				Location = new Point(16, 16),
				AutoSize = true
			};

			DodajPole("Nazwa Turnieju", _nazwaTurniejuTextBox, lewaKarta, 16, 54, 280);

			var lblDyscyplina = new Label { Text = "Dyscyplina", Tag = "Secondary", Location = new Point(16, 114), AutoSize = true };
			_dyscyplinaComboBox.Location = new Point(16, 134);
			_dyscyplinaComboBox.Width = 280;
			_dyscyplinaComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			_dyscyplinaComboBox.Items.AddRange(new object[] { "Piłka nożna", "Koszykówka", "Siatkówka" });
			_dyscyplinaComboBox.SelectedIndex = 0;
			lewaKarta.Controls.AddRange(new Control[] { lblDyscyplina, _dyscyplinaComboBox });

			DodajPole("Lokalizacja / Stadion", _lokalizacjaTextBox, lewaKarta, 16, 174, 280);

			var lblData = new Label { Text = "Data rozpoczęcia", Tag = "Secondary", Location = new Point(16, 234), AutoSize = true };
			_dataPicker.Location = new Point(16, 254);
			_dataPicker.Width = 280;
			_dataPicker.Format = DateTimePickerFormat.Short;
			lewaKarta.Controls.AddRange(new Control[] { lblData, _dataPicker });

			var utworzButton = new Button
			{
				Text = "➕ Dodaj Turniej",
				Location = new Point(16, 314),
				Size = new Size(280, 44),
				Tag = "Success"
			};
			utworzButton.Click += (_, _) => UtworzTurniej();
			lewaKarta.Controls.Add(utworzButton);

			lewaKarta.Controls.Add(lewyNaglowek);
			glownyPanel.Controls.Add(lewaKarta, 0, 0);

			// --- PRAWA KARTA: DRUŻYNY I ZAWODNICY ---
			var prawaKarta = new Panel
			{
				Dock = DockStyle.Fill,
				Tag = "Card",
				Padding = new Padding(16),
				Margin = new Padding(8)
			};

			var prawyNaglowek = new Label
			{
				Text = "Rejestracja Drużyn i Zawodników",
				Tag = "SubHeader",
				Location = new Point(16, 16),
				AutoSize = true
			};

			var lblWyborTurnieju = new Label { Text = "Aktywny turniej:", Tag = "Secondary", Location = new Point(16, 48), AutoSize = true };
			_turniejeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			_turniejeComboBox.DisplayMember = "Nazwa";
			_turniejeComboBox.ValueMember = "Id";
			_turniejeComboBox.Location = new Point(16, 68);
			_turniejeComboBox.Width = 430;
			_turniejeComboBox.SelectedIndexChanged += (_, _) => ZaladujDruzyny();
			prawaKarta.Controls.AddRange(new Control[] { lblWyborTurnieju, _turniejeComboBox });

			// Sekcja drużyn
			var lblDruzyny = new Label { Text = "Zarejestrowane drużyny w tym turnieju:", Tag = "Secondary", Location = new Point(16, 108), AutoSize = true };
			_druzynyListBox.Location = new Point(16, 128);
			_druzynyListBox.Size = new Size(430, 120);
			_druzynyListBox.DisplayMember = "Nazwa";
			prawaKarta.Controls.AddRange(new Control[] { lblDruzyny, _druzynyListBox });

			DodajPole("Nazwa nowej drużyny", _nazwaDruzynyTextBox, prawaKarta, 16, 260, 280);
			var dodajDruzyneButton = new Button
			{
				Text = "➕ Dodaj drużynę",
				Location = new Point(310, 280),
				Size = new Size(136, 32),
				Tag = "Default"
			};
			dodajDruzyneButton.Click += (_, _) => DodajDruzyne();
			prawaKarta.Controls.Add(dodajDruzyneButton);

			// Sekcja zawodników
			var zawodnikGroupBox = new GroupBox
			{
				Text = " Dodaj Zawodnika do wybranej drużyny ",
				Location = new Point(16, 336),
				Size = new Size(430, 140),
				FlatStyle = FlatStyle.Flat
			};

			var lblImie = new Label { Text = "Imię", Tag = "Secondary", Location = new Point(16, 28), AutoSize = true };
			_imieTextBox.Location = new Point(16, 48);
			_imieTextBox.Width = 180;
			_imieTextBox.Font = Theme.RegularFont;

			var lblNazwisko = new Label { Text = "Nazwisko", Tag = "Secondary", Location = new Point(210, 28), AutoSize = true };
			_nazwiskoTextBox.Location = new Point(210, 48);
			_nazwiskoTextBox.Width = 180;
			_nazwiskoTextBox.Font = Theme.RegularFont;

			var dodajZawodnikaButton = new Button
			{
				Text = "🏃 Dodaj zawodnika",
				Location = new Point(16, 88),
				Size = new Size(374, 38),
				Tag = "Primary"
			};
			dodajZawodnikaButton.Click += (_, _) => DodajZawodnika();

			zawodnikGroupBox.Controls.AddRange(new Control[] { lblImie, _imieTextBox, lblNazwisko, _nazwiskoTextBox, dodajZawodnikaButton });
			prawaKarta.Controls.Add(zawodnikGroupBox);

			prawaKarta.Controls.Add(prawyNaglowek);
			glownyPanel.Controls.Add(prawaKarta, 1, 0);

			// WinForms z-order: Fill first, then Top
			Controls.Add(glownyPanel);
			Controls.Add(banerPanel);

			// Ładowanie i motyw
			Theme.ApplyTheme(this);
			ZaladujTurnieje(wybranyTurniejId);
		}

		private void DodajPole(string etykieta, TextBox pole, Panel panel, int x, int y, int szerokosc)
		{
			var label = new Label
			{
				Text = etykieta,
				Location = new Point(x, y),
				AutoSize = true,
				Tag = "Secondary"
			};
			pole.Location = new Point(x, y + 20);
			pole.Width = szerokosc;
			panel.Controls.AddRange(new Control[] { label, pole });
		}

		private void ZaladujTurnieje(int? preselectId = null)
		{
			var turnieje = _turniejService.PobierzTurnieje();
			_turniejeComboBox.DataSource = turnieje;

			if (preselectId.HasValue)
			{
				_turniejeComboBox.SelectedValue = preselectId.Value;
			}
			ZaladujDruzyny();
		}

		private int? GetSelectedTurniejId()
		{
			if (_turniejeComboBox.SelectedValue is int id)
				return id;
			if (_turniejeComboBox.SelectedItem is Turniej turniej)
				return turniej.Id;
			return null;
		}

		private void ZaladujDruzyny()
		{
			var turniejId = GetSelectedTurniejId();
			if (turniejId.HasValue)
			{
				_druzynyListBox.DataSource = _druzynaService.PobierzDruzynyTurnieju(turniejId.Value);
			}
			else
			{
				_druzynyListBox.DataSource = null;
			}
		}

		private void UtworzTurniej()
		{
			try
			{
				var t = _turniejService.UtworzTurniej(
					_nazwaTurniejuTextBox.Text,
					_dyscyplinaComboBox.Text,
					_dataPicker.Value,
					_lokalizacjaTextBox.Text);

				_nazwaTurniejuTextBox.Clear();
				_lokalizacjaTextBox.Clear();
				ZaladujTurnieje(t.Id);
				MessageBox.Show("Turniej został pomyślnie utworzony.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void DodajDruzyne()
		{
			var turniejId = GetSelectedTurniejId();
			if (!turniejId.HasValue)
			{
				MessageBox.Show("Wybierz najpierw turniej z listy.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				_druzynaService.DodajDruzyneDoTurnieju(turniejId.Value, _nazwaDruzynyTextBox.Text);
				_nazwaDruzynyTextBox.Clear();
				ZaladujDruzyny();
				MessageBox.Show("Drużyna została dodana.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void DodajZawodnika()
		{
			if (_druzynyListBox.SelectedItem is not Drużyna druzyna)
			{
				MessageBox.Show("Wybierz drużynę z listy, do której chcesz dodać zawodnika.", "Wybierz drużynę", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				_druzynaService.DodajZawodnika(druzyna.Id, _imieTextBox.Text, _nazwiskoTextBox.Text);
				_imieTextBox.Clear();
				_nazwiskoTextBox.Clear();
				ZaladujDruzyny();
				MessageBox.Show("Zawodnik został zarejestrowany.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
