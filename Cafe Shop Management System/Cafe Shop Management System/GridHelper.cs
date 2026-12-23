using System.Drawing;
using System.Windows.Forms;

namespace Cafe_Shop_Management_System
{
    /// <summary>
    /// Makes a DataGridView that is bound to a List: readable header text,
    /// friendly column names, hidden technical columns, columns that fit the grid width.
    /// </summary>
    internal static class GridHelper
    {
        // headers: "PropertyName=Header text"   hidden: property names to hide
        public static void Setup(DataGridView grid, string[] headers, string[] hidden)
        {
            // header text must be visible (it was Transparent before)
            grid.EnableHeadersVisualStyles = false;
            // cell text must not inherit a light color from the parent panel
            grid.DefaultCellStyle.ForeColor = Color.Black;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(7, 99, 102);

            // columns share the grid width: no horizontal scroll bar
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.AllowUserToResizeRows = false;

            foreach (string name in hidden)
            {
                if (grid.Columns.Contains(name)) grid.Columns[name].Visible = false;
            }

            foreach (string pair in headers)
            {
                int eq = pair.IndexOf('=');
                if (eq < 0) continue;
                string name = pair.Substring(0, eq);
                if (grid.Columns.Contains(name)) grid.Columns[name].HeaderText = pair.Substring(eq + 1);
            }

            // the id column does not need much room
            if (grid.Columns.Contains("ID")) grid.Columns["ID"].FillWeight = 40;
        }
    }
}
