using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartRoom.WinForms.UI
{
    public static class Theme
    {
        public static readonly Color PrimaryColor = Color.FromArgb(30, 58, 95);
        public static readonly Color AccentColor = Color.FromArgb(46, 134, 222);
        public static readonly Color SuccessColor = Color.FromArgb(39, 174, 96);
        public static readonly Color DangerColor = Color.FromArgb(231, 76, 60);
        public static readonly Color BackgroundColor = Color.FromArgb(245, 247, 250);
        public static readonly Font DefaultFont = new Font("Segoe UI", 10F, FontStyle.Regular);

        public static void StyleGrid(DataGridView grid)
        {
            if (grid == null)
            {
                throw new ArgumentNullException("grid");
            }

            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = BackgroundColor;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.Font = DefaultFont;
            grid.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = AccentColor;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 240, 246);
        }

        public static void StylePrimaryButton(Button button)
        {
            if (button == null)
            {
                throw new ArgumentNullException("button");
            }

            button.BackColor = AccentColor;
            button.ForeColor = Color.White;
            button.Font = DefaultFont;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 115, 193);
            button.Cursor = Cursors.Hand;
        }

        public static void StyleDangerButton(Button button)
        {
            if (button == null)
            {
                throw new ArgumentNullException("button");
            }

            button.BackColor = DangerColor;
            button.ForeColor = Color.White;
            button.Font = DefaultFont;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(196, 55, 42);
            button.Cursor = Cursors.Hand;
        }
    }
}
