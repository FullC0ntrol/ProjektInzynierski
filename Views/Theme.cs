using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProjektInzynierski.Views
{
	public static class Theme
	{
		public static readonly Color BackColor = Color.FromArgb(18, 18, 20);
		public static readonly Color CardColor = Color.FromArgb(28, 28, 30);
		public static readonly Color ControlBackColor = Color.FromArgb(44, 44, 46);
		public static readonly Color ForeColor = Color.White;
		public static readonly Color SecondaryForeColor = Color.FromArgb(174, 174, 178);
		public static readonly Color PrimaryAccent = Color.FromArgb(0, 210, 255); // Vibrant Cyan
		public static readonly Color SuccessAccent = Color.FromArgb(50, 215, 75); // Neon Green
		public static readonly Color ErrorAccent = Color.FromArgb(255, 69, 58); // Neon Red

		public static readonly Font HeaderFont = new Font("Segoe UI Semibold", 18, FontStyle.Bold);
		public static readonly Font SubHeaderFont = new Font("Segoe UI Semibold", 11, FontStyle.Bold);
		public static readonly Font RegularFont = new Font("Segoe UI", 10, FontStyle.Regular);
		public static readonly Font BoldFont = new Font("Segoe UI Semibold", 10, FontStyle.Bold);

		public static void ApplyTheme(Form form)
		{
			form.BackColor = BackColor;
			form.ForeColor = ForeColor;
			form.Font = RegularFont;

			ApplyToChildren(form);
		}

		private static void ApplyToChildren(Control parent)
		{
			foreach (Control control in parent.Controls)
			{
				ApplyToControl(control);
			}
		}

		private static void ApplyToControl(Control control)
		{
			if (control is Panel panel)
			{
				if (panel.Tag?.ToString() == "Card")
				{
					panel.BackColor = CardColor;
				}
				else
				{
					panel.BackColor = BackColor;
				}
				panel.ForeColor = ForeColor;
				ApplyToChildren(panel);
			}
			else if (control is TableLayoutPanel tableLayout)
			{
				tableLayout.BackColor = BackColor;
				tableLayout.ForeColor = ForeColor;
				ApplyToChildren(tableLayout);
			}
			else if (control is GroupBox groupBox)
			{
				groupBox.ForeColor = PrimaryAccent;
				groupBox.Font = SubHeaderFont;
				groupBox.BackColor = CardColor;
				ApplyToChildren(groupBox);
			}
			else if (control is Label label)
			{
				if (label.Tag?.ToString() == "Header")
				{
					label.Font = HeaderFont;
					label.ForeColor = PrimaryAccent;
				}
				else if (label.Tag?.ToString() == "SubHeader")
				{
					label.Font = SubHeaderFont;
					label.ForeColor = ForeColor;
				}
				else if (label.Tag?.ToString() == "Secondary")
				{
					label.Font = RegularFont;
					label.ForeColor = SecondaryForeColor;
				}
				else
				{
					label.Font = RegularFont;
					label.ForeColor = ForeColor;
				}
			}
			else if (control is Button button)
			{
				button.FlatStyle = FlatStyle.Flat;
				button.FlatAppearance.BorderSize = 1;
				button.Font = BoldFont;
				button.Cursor = Cursors.Hand;

				if (button.Tag?.ToString() == "Primary")
				{
					button.BackColor = PrimaryAccent;
					button.ForeColor = Color.Black;
					button.FlatAppearance.BorderColor = PrimaryAccent;
				}
				else if (button.Tag?.ToString() == "Success")
				{
					button.BackColor = SuccessAccent;
					button.ForeColor = Color.Black;
					button.FlatAppearance.BorderColor = SuccessAccent;
				}
				else
				{
					button.BackColor = ControlBackColor;
					button.ForeColor = ForeColor;
					button.FlatAppearance.BorderColor = SecondaryForeColor;
				}
			}
			else if (control is TextBox textBox)
			{
				textBox.BackColor = ControlBackColor;
				textBox.ForeColor = ForeColor;
				textBox.BorderStyle = BorderStyle.FixedSingle;
				textBox.Font = RegularFont;
			}
			else if (control is ComboBox comboBox)
			{
				comboBox.BackColor = ControlBackColor;
				comboBox.ForeColor = ForeColor;
				comboBox.FlatStyle = FlatStyle.Flat;
				comboBox.Font = RegularFont;
			}
			else if (control is ListBox listBox)
			{
				listBox.BackColor = ControlBackColor;
				listBox.ForeColor = ForeColor;
				listBox.BorderStyle = BorderStyle.FixedSingle;
				listBox.Font = RegularFont;
			}
			else if (control is NumericUpDown numericUpDown)
			{
				numericUpDown.BackColor = ControlBackColor;
				numericUpDown.ForeColor = ForeColor;
				numericUpDown.BorderStyle = BorderStyle.FixedSingle;
			}
			else if (control is DateTimePicker dateTimePicker)
			{
				dateTimePicker.CalendarMonthBackground = ControlBackColor;
				dateTimePicker.CalendarTitleBackColor = ControlBackColor;
				dateTimePicker.CalendarTitleForeColor = ForeColor;
				dateTimePicker.CalendarTrailingForeColor = SecondaryForeColor;
				dateTimePicker.Font = RegularFont;
			}
			else if (control is DataGridView grid)
			{
				grid.BackgroundColor = CardColor;
				grid.ForeColor = ForeColor;
				grid.GridColor = ControlBackColor;
				grid.BorderStyle = BorderStyle.None;
				grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
				grid.RowHeadersVisible = false;

				grid.EnableHeadersVisualStyles = false;
				grid.ColumnHeadersDefaultCellStyle.BackColor = ControlBackColor;
				grid.ColumnHeadersDefaultCellStyle.ForeColor = PrimaryAccent;
				grid.ColumnHeadersDefaultCellStyle.Font = BoldFont;
				grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = ControlBackColor;

				grid.DefaultCellStyle.BackColor = CardColor;
				grid.DefaultCellStyle.ForeColor = ForeColor;
				grid.DefaultCellStyle.SelectionBackColor = ControlBackColor;
				grid.DefaultCellStyle.SelectionForeColor = PrimaryAccent;
				grid.DefaultCellStyle.Font = RegularFont;

				grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(32, 32, 35);
			}
			else
			{
				// For any other container-like controls, recurse
				if (control.HasChildren)
				{
					ApplyToChildren(control);
				}
			}
		}
	}
}
