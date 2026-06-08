using System;
using System.Drawing;
using System.Windows.Forms;
using ProjektInzynierski.Models;
using ProjektInzynierski.Services.Turnieje;
using ProjektInzynierski.Services.Wyniki;

namespace ProjektInzynierski.Views
{
	public class FormTabelaKlasyfikacji : Form
	{
		private readonly TurniejService _turniejService = new TurniejService();
		private readonly WynikService _wynikService = new WynikService();
		private readonly ComboBox _turniejeComboBox = new ComboBox();
		private readonly DataGridView _tabelaGrid = new DataGridView();

		public FormTabelaKlasyfikacji(int? wybranyTurniejId = null)
		{
			Text = "Tabela Wyników i Klasyfikacja Generalna";
			StartPosition = FormStartPosition.CenterParent;
			Size = new Size(840, 560);
			MinimumSize = new Size(840, 560);

			// --- BANER ---
			var banerPanel = new Panel
			{
				Dock = DockStyle.Top,
				Height = 70,
				BackColor = Color.FromArgb(24, 24, 28)
			};

			var naglowek = new Label
			{
				Text = "Klasyfikacja Turniejowa i Statystyki Drużyn 📊",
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

			// --- PANEL FILTRA ---
			var filtrPanel = new Panel
			{
				Dock = DockStyle.Top,
				Height = 60,
				BackColor = Theme.BackColor,
				Padding = new Padding(12)
			};

			var lblTurniej = new Label
			{
				Text = "Wybierz turniej:",
				Tag = "Secondary",
				Location = new Point(24, 20),
				AutoSize = true
			};

			_turniejeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			_turniejeComboBox.DisplayMember = "Nazwa";
			_turniejeComboBox.ValueMember = "Id";
			_turniejeComboBox.Location = new Point(140, 16);
			_turniejeComboBox.Width = 460;
			_turniejeComboBox.SelectedIndexChanged += (_, _) => ZaladujTabele();

			var odswiezButton = new Button
			{
				Text = "🔄 Odśwież tabelę",
				Location = new Point(620, 12),
				Size = new Size(160, 32),
				Tag = "Secondary"
			};
			odswiezButton.Click += (_, _) => ZaladujTabele();

			filtrPanel.Controls.AddRange(new Control[] { lblTurniej, _turniejeComboBox, odswiezButton });

			// --- OBSZAR TABELI ---
			var tabelaPanel = new Panel
			{
				Dock = DockStyle.Fill,
				Tag = "Card",
				Padding = new Padding(16)
			};

			_tabelaGrid.Dock = DockStyle.Fill;
			_tabelaGrid.ReadOnly = true;
			_tabelaGrid.AllowUserToAddRows = false;
			_tabelaGrid.AllowUserToDeleteRows = false;
			_tabelaGrid.AllowUserToResizeRows = false;
			_tabelaGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			_tabelaGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			_tabelaGrid.MultiSelect = false;

			tabelaPanel.Controls.Add(_tabelaGrid);

			// WinForms z-order: Fill first, then Top panels in reverse visual order
			Controls.Add(tabelaPanel);
			Controls.Add(filtrPanel);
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
			ZaladujTabele();
		}

		private int? GetSelectedTurniejId()
		{
			if (_turniejeComboBox.SelectedValue is int id)
				return id;
			if (_turniejeComboBox.SelectedItem is Turniej turniej)
				return turniej.Id;
			return null;
		}

		private void ZaladujTabele()
		{
			var turniejId = GetSelectedTurniejId();
			if (turniejId.HasValue)
			{
				try
				{
					var dane = _wynikService.PobierzKlasyfikacje(turniejId.Value);
					_tabelaGrid.DataSource = dane;

					if (_tabelaGrid.Columns.Count > 0)
					{
						if (_tabelaGrid.Columns["NazwaDrużyny"] != null)
							_tabelaGrid.Columns["NazwaDrużyny"]!.HeaderText = "Nazwa Drużyny";
						if (_tabelaGrid.Columns["Mecze"] != null)
							_tabelaGrid.Columns["Mecze"]!.HeaderText = "Mecze Rozegrane";
						if (_tabelaGrid.Columns["Wygrane"] != null)
							_tabelaGrid.Columns["Wygrane"]!.HeaderText = "Zwycięstwa";
						if (_tabelaGrid.Columns["Remisy"] != null)
							_tabelaGrid.Columns["Remisy"]!.HeaderText = "Remisy";
						if (_tabelaGrid.Columns["Przegrane"] != null)
							_tabelaGrid.Columns["Przegrane"]!.HeaderText = "Porażki";
						if (_tabelaGrid.Columns["Punkty"] != null)
							_tabelaGrid.Columns["Punkty"]!.HeaderText = "Punkty";
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message, "Błąd pobierania klasyfikacji", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			else
			{
				_tabelaGrid.DataSource = null;
			}
		}
	}
}
