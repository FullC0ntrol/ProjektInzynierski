using System;
using System.Drawing;
using System.Windows.Forms;
using ProjektInzynierski.Models;
using ProjektInzynierski.Services.Mecze;
using ProjektInzynierski.Services.Turnieje;
using ProjektInzynierski.Services.Wyniki;

namespace ProjektInzynierski.Views
{
	public class FormPanelSedziego : Form
	{
		private readonly TurniejService _turniejService = new TurniejService();
		private readonly MeczService _meczService = new MeczService();
		private readonly WynikService _wynikService = new WynikService();
		
		private readonly ComboBox _turniejeComboBox = new ComboBox();
		private readonly ComboBox _meczeComboBox = new ComboBox();
		private readonly Label _gospodarzLabel = new Label();
		private readonly Label _goscLabel = new Label();
		private readonly NumericUpDown _punktyGospodarz = new NumericUpDown();
		private readonly NumericUpDown _punktyGosc = new NumericUpDown();

		public FormPanelSedziego(int? wybranyTurniejId = null)
		{
			Text = "Wprowadzanie Wyników - Panel Sędziego";
			StartPosition = FormStartPosition.CenterParent;
			Size = new Size(840, 500);
			MinimumSize = new Size(840, 500);

			// --- BANER ---
			var banerPanel = new Panel
			{
				Dock = DockStyle.Top,
				Height = 70,
				BackColor = Color.FromArgb(24, 24, 28)
			};

			var naglowek = new Label
			{
				Text = "Panel Sędziowski: Wprowadzanie i Korekta Wyników ⚖️",
				Tag = "SubHeader",
				Location = new Point(24, 20),
				AutoSize = true
			};

			var autorLabel = new Label
			{
				Text = "Autor: Maciej Strączek",
				Tag = "Secondary",
				Location = new Point(620, 24),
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
			glownyPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
			glownyPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

			// --- LEWA KARTA: WYBÓR MECZU ---
			var lewaKarta = new Panel
			{
				Dock = DockStyle.Fill,
				Tag = "Card",
				Padding = new Padding(16),
				Margin = new Padding(8)
			};

			var lewyNaglowek = new Label
			{
				Text = "Wybór Rozgrywki",
				Tag = "SubHeader",
				Location = new Point(16, 16),
				AutoSize = true
			};

			var lblTurniej = new Label { Text = "Turniej:", Tag = "Secondary", Location = new Point(16, 50), AutoSize = true };
			_turniejeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			_turniejeComboBox.DisplayMember = "Nazwa";
			_turniejeComboBox.ValueMember = "Id";
			_turniejeComboBox.Location = new Point(16, 70);
			_turniejeComboBox.Width = 340;
			_turniejeComboBox.SelectedIndexChanged += (_, _) => ZaladujMecze();

			var lblMecz = new Label { Text = "Mecz:", Tag = "Secondary", Location = new Point(16, 115), AutoSize = true };
			_meczeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			_meczeComboBox.Location = new Point(16, 135);
			_meczeComboBox.Width = 340;
			_meczeComboBox.FormattingEnabled = true;
			_meczeComboBox.Format += (_, e) =>
			{
				if (e.ListItem is Mecz mecz)
				{
					var gosp = mecz.Gospodarz?.Nazwa ?? "Gospodarz";
					var gosc = mecz.Gość?.Nazwa ?? "Gość";
					e.Value = $"{mecz.Data:g} | {gosp} - {gosc} ({mecz.Status})";
				}
			};
			_meczeComboBox.SelectedIndexChanged += (_, _) => AktualizujDruzynyIPunkty();

			var odswiezButton = new Button
			{
				Text = "🔄 Odśwież mecze",
				Location = new Point(16, 190),
				Size = new Size(160, 36),
				Tag = "Secondary"
			};
			odswiezButton.Click += (_, _) => ZaladujMecze();

			lewaKarta.Controls.AddRange(new Control[]
			{
				lewyNaglowek,
				lblTurniej,
				_turniejeComboBox,
				lblMecz,
				_meczeComboBox,
				odswiezButton
			});
			glownyPanel.Controls.Add(lewaKarta, 0, 0);

			// --- PRAWA KARTA: WPROWADZANIE WYNIKÓW ---
			var prawaKarta = new Panel
			{
				Dock = DockStyle.Fill,
				Tag = "Card",
				Padding = new Padding(16),
				Margin = new Padding(8)
			};

			var prawyNaglowek = new Label
			{
				Text = "Protokół Wyniku",
				Tag = "SubHeader",
				Location = new Point(16, 16),
				AutoSize = true
			};

			// Gospodarz
			_gospodarzLabel.Location = new Point(16, 60);
			_gospodarzLabel.Size = new Size(160, 40);
			_gospodarzLabel.Tag = "SubHeader";
			_gospodarzLabel.Text = "-";
			_gospodarzLabel.TextAlign = ContentAlignment.MiddleCenter;

			_punktyGospodarz.Location = new Point(16, 110);
			_punktyGospodarz.Size = new Size(160, 36);
			_punktyGospodarz.Maximum = 999;
			_punktyGospodarz.Font = new Font("Segoe UI", 16, FontStyle.Bold);
			_punktyGospodarz.TextAlign = HorizontalAlignment.Center;

			// VS Label
			var vsLabel = new Label
			{
				Text = "VS",
				Font = new Font("Segoe UI Semibold", 16, FontStyle.Bold),
				ForeColor = Theme.PrimaryAccent,
				Location = new Point(176, 85),
				Size = new Size(40, 40),
				TextAlign = ContentAlignment.MiddleCenter
			};

			// Gość
			_goscLabel.Location = new Point(216, 60);
			_goscLabel.Size = new Size(160, 40);
			_goscLabel.Tag = "SubHeader";
			_goscLabel.Text = "-";
			_goscLabel.TextAlign = ContentAlignment.MiddleCenter;

			_punktyGosc.Location = new Point(216, 110);
			_punktyGosc.Size = new Size(160, 36);
			_punktyGosc.Maximum = 999;
			_punktyGosc.Font = new Font("Segoe UI", 16, FontStyle.Bold);
			_punktyGosc.TextAlign = HorizontalAlignment.Center;

			// Zapisz button
			var zapiszButton = new Button
			{
				Text = "💾 Zapisz wynik",
				Location = new Point(16, 190),
				Size = new Size(360, 44),
				Tag = "Primary"
			};
			zapiszButton.Click += (_, _) => ZapiszWynik();

			prawaKarta.Controls.AddRange(new Control[]
			{
				prawyNaglowek,
				_gospodarzLabel,
				_punktyGospodarz,
				vsLabel,
				_goscLabel,
				_punktyGosc,
				zapiszButton
			});
			glownyPanel.Controls.Add(prawaKarta, 1, 0);

			// WinForms z-order: Fill first, then Top
			Controls.Add(glownyPanel);
			Controls.Add(banerPanel);

			// Ładowanie i motyw
			Theme.ApplyTheme(this);
			ZaladujTurnieje(wybranyTurniejId);
		}

		private void ZaladujTurnieje(int? preselectId = null)
		{
			var turnieje = _turniejService.PobierzTurnieje();
			_turniejeComboBox.DataSource = turnieje;

			if (preselectId.HasValue)
			{
				_turniejeComboBox.SelectedValue = preselectId.Value;
			}
			ZaladujMecze();
		}

		private int? GetSelectedTurniejId()
		{
			if (_turniejeComboBox.SelectedValue is int id)
				return id;
			if (_turniejeComboBox.SelectedItem is Turniej turniej)
				return turniej.Id;
			return null;
		}

		private void ZaladujMecze()
		{
			var turniejId = GetSelectedTurniejId();
			if (turniejId.HasValue)
			{
				var mecze = _meczService.PobierzMeczeTurnieju(turniejId.Value);
				_meczeComboBox.DataSource = null;
				_meczeComboBox.DataSource = mecze;
			}
			else
			{
				_meczeComboBox.DataSource = null;
			}
			AktualizujDruzynyIPunkty();
		}

		private void AktualizujDruzynyIPunkty()
		{
			if (_meczeComboBox.SelectedItem is Mecz mecz)
			{
				_gospodarzLabel.Text = mecz.Gospodarz?.Nazwa ?? "Gospodarz";
				_goscLabel.Text = mecz.Gość?.Nazwa ?? "Gość";

				if (mecz.Status == "Zakończony" && mecz.Wynik != null)
				{
					_punktyGospodarz.Value = mecz.Wynik.PunktyGospodarz;
					_punktyGosc.Value = mecz.Wynik.PunktyGość;
				}
				else
				{
					_punktyGospodarz.Value = 0;
					_punktyGosc.Value = 0;
				}
			}
			else
			{
				_gospodarzLabel.Text = "-";
				_goscLabel.Text = "-";
				_punktyGospodarz.Value = 0;
				_punktyGosc.Value = 0;
			}
		}

		private void ZapiszWynik()
		{
			if (_meczeComboBox.SelectedItem is not Mecz mecz)
			{
				MessageBox.Show("Wybierz najpierw mecz z listy.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				_wynikService.ZapiszWynik(mecz.Id, (int)_punktyGospodarz.Value, (int)_punktyGosc.Value);
				MessageBox.Show("Wynik został pomyślnie zapisany w bazie.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
				ZaladujMecze();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Błąd zapisu", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
