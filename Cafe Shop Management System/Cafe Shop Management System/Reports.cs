using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Cafe_Shop_Management_System
{
    internal class ReportsPage : UserControl
    {
        private static readonly Color Brown = Color.FromArgb(107, 58, 31), Dark = Color.FromArgb(46, 29, 22), Orange = Color.FromArgb(196, 101, 34);
        private readonly DataGridView grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, BackgroundColor = Color.White, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        private readonly Label title = new Label { Dock = DockStyle.Top, Height = 48, Font = new Font("Arial", 18, FontStyle.Bold) };
        private readonly Label summary = new Label { Dock = DockStyle.Bottom, Height = 34, Font = new Font("Arial", 11, FontStyle.Bold) };
        private readonly DateTimePicker from = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 120, Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1) };
        private readonly DateTimePicker to = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 120 };
        private readonly Panel chart = new Panel { Dock = DockStyle.Right, Width = 420, BackColor = Color.White };
        private readonly FlowLayoutPanel extra = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        private readonly TextBox note = new TextBox { Width = 160 }, cost = new TextBox { Width = 70 };
        private DataTable days = new DataTable();
        private string view = "Sales Report";

        public ReportsPage()
        {
            ForeColor = Color.Black;
            BackColor = Color.White;
            var menu = new FlowLayoutPanel { Dock = DockStyle.Left, Width = 180, BackColor = Dark, FlowDirection = FlowDirection.TopDown, Padding = new Padding(8) };
            foreach (string name in new[] { "Sales Report", "Daily Report", "Monthly Report", "Product Report", "Order History", "Expense Report", "Low Stock" })
            {
                string chosen = name;
                menu.Controls.Add(Btn(name, Dark, 160, () => Open(chosen)));
            }
            menu.Controls.Add(Btn("Backup Database", Dark, 160, Backup));

            var filters = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48 };
            filters.Controls.Add(new Label { Text = "From:", AutoSize = true, Margin = new Padding(3, 9, 3, 0) });
            filters.Controls.Add(from);
            filters.Controls.Add(new Label { Text = "To:", AutoSize = true, Margin = new Padding(12, 9, 3, 0) });
            filters.Controls.Add(to);
            filters.Controls.Add(Btn("View Report", Brown, 110, Refill));
            filters.Controls.Add(extra);

            var exports = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, FlowDirection = FlowDirection.RightToLeft };
            exports.Controls.Add(Btn("Export Excel", Color.FromArgb(30, 125, 60), 120, ExportExcel));
            exports.Controls.Add(Btn("Export PDF", Color.FromArgb(200, 40, 40), 120, ExportPdf));

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            body.Controls.Add(grid);
            body.Controls.Add(chart);
            body.Controls.Add(filters);
            body.Controls.Add(title);
            body.Controls.Add(summary);
            body.Controls.Add(exports);
            Controls.Add(body);
            Controls.Add(menu);

            chart.Paint += DrawChart;
            chart.Resize += (s, e) => chart.Invalidate();
            VisibleChanged += (s, e) => { if (Visible) Try(() => Open(view)); };
        }

        private static Button Btn(string text, Color color, int width, Action action)
        {
            var b = new Button { Text = text, Width = width, Height = 34, BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (s, e) => Try(action);
            return b;
        }

        private static void Try(Action action)
        {
            try { Store.EnsureTables(); action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        }

        private void Open(string name)
        {
            view = name;
            if (name == "Daily Report") { from.Value = DateTime.Today; to.Value = DateTime.Today; }
            if (name == "Sales Report" || name == "Monthly Report") { to.Value = DateTime.Today; from.Value = new DateTime(DateTime.Today.Year, name == "Monthly Report" ? 1 : DateTime.Today.Month, 1); }
            extra.Controls.Clear();
            if (name == "Order History") extra.Controls.Add(Btn("Cancel Order", Orange, 110, Cancel));
            if (name == "Expense Report")
            {
                extra.Controls.Add(new Label { Text = "Item / $", AutoSize = true, Margin = new Padding(3, 9, 3, 0) });
                extra.Controls.Add(note);
                extra.Controls.Add(cost);
                extra.Controls.Add(Btn("Add", Orange, 60, AddExpense));
            }
            Refill();
        }

        private void Refill()
        {
            DateTime a = from.Value.Date, b = to.Value.Date.AddDays(1);
            const string paid = " FROM orders WHERE cancelled = 0 AND order_date >= @p0 AND order_date < @p1";
            days = Db.Get("SELECT CONVERT(varchar(10), order_date, 23) AS [Date], COUNT(*) AS [Total Orders], SUM(total) AS [Total Sales ($)]" + paid + " GROUP BY CONVERT(varchar(10), order_date, 23) ORDER BY 1", a, b);
            string sql = null;
            if (view == "Monthly Report") sql = "SELECT CONVERT(varchar(7), order_date, 23) AS [Month], COUNT(*) AS [Total Orders], SUM(total) AS [Total Sales ($)]" + paid + " GROUP BY CONVERT(varchar(7), order_date, 23) ORDER BY 1";
            if (view == "Product Report") sql = "SELECT i.prod_name AS [Product], SUM(i.qty) AS [Sold], SUM(i.qty * i.price) AS [Before Discount ($)] FROM order_items i JOIN orders o ON o.id = i.order_id WHERE o.cancelled = 0 AND o.order_date >= @p0 AND o.order_date < @p1 GROUP BY i.prod_name";
            if (view == "Order History") sql = "SELECT o.id AS [Order No], ISNULL(c.name, 'Walk-in') AS [Customer], o.cashier AS [Cashier], o.total AS [Total ($)], o.order_date AS [Date], o.cancelled AS [Cancelled] FROM orders o LEFT JOIN customers c ON c.id = o.customer_id WHERE o.order_date >= @p0 AND o.order_date < @p1 ORDER BY o.id DESC";
            if (view == "Expense Report") sql = "SELECT spent_at AS [Date], note AS [Expense], amount AS [Amount ($)] FROM expenses WHERE spent_at >= @p0 AND spent_at < @p1 ORDER BY id DESC";
            if (view == "Low Stock") sql = "SELECT prod_id AS [Product ID], prod_name AS [Product], prod_stock AS [Stock] FROM products WHERE prod_stock <= 5";
            grid.DataSource = sql == null ? days : Db.Get(sql, a, b);
            GridHelper.Setup(grid, new string[0], new string[0]);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Brown;

            decimal sales = days.Rows.Cast<DataRow>().Sum(r => Convert.ToDecimal(r[2]));
            decimal spent = Convert.ToDecimal(Db.Get("SELECT ISNULL(SUM(amount),0) FROM expenses WHERE spent_at >= @p0 AND spent_at < @p1", a, b).Rows[0][0]);
            summary.Text = "Sales: $" + sales.ToString("0.00") + "     Expenses: $" + spent.ToString("0.00") + "     Net: $" + (sales - spent).ToString("0.00");
            title.Text = view;
            chart.Invalidate();
        }

        private void DrawChart(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            using (var head = new Font("Arial", 11, FontStyle.Bold))
            using (var small = new Font("Arial", 8))
            using (var bar = new SolidBrush(Brown))
            using (var center = new StringFormat { Alignment = StringAlignment.Center })
            {
                g.DrawString("Sales Chart", head, Brushes.Black, 16, 4);
                var rows = days.Rows.Cast<DataRow>().Reverse().Take(7).Reverse().ToList();   // last 7 days with sales
                if (rows.Count == 0) { g.DrawString("No sales in this period", small, Brushes.Gray, 16, 40); return; }
                float max = Math.Max(1f, rows.Max(r => Convert.ToSingle(r[2])));
                float bottom = chart.Height - 30, height = bottom - 50, slot = (chart.Width - 30f) / 7;
                g.DrawLine(Pens.Silver, 15, bottom, chart.Width - 15, bottom);
                for (int i = 0; i < rows.Count; i++)
                {
                    float x = 15 + i * slot, h = Math.Max(0, height * Convert.ToSingle(rows[i][2]) / max);
                    g.FillRectangle(bar, x + slot * 0.2f, bottom - h, slot * 0.6f, h);
                    g.DrawString("$" + Convert.ToDecimal(rows[i][2]).ToString("0.##"), small, Brushes.Black, x + slot / 2, bottom - h - 15, center);
                    g.DrawString(((string)rows[i][0]).Substring(5), small, Brushes.Black, x + slot / 2, bottom + 6, center);
                }
            }
        }

        private void Cancel()
        {
            if (grid.CurrentRow == null) { MessageBox.Show("Select an order first."); return; }
            int id = Convert.ToInt32(grid.CurrentRow.Cells[0].Value);
            if (MessageBox.Show("Cancel order #" + id + "?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Db.CancelOrder(id);
            Refill();
        }

        private void AddExpense()
        {
            decimal amount;
            if (note.Text.Trim() == "" || !decimal.TryParse(cost.Text, out amount) || amount <= 0) { MessageBox.Show("Enter a description and an amount."); return; }
            Db.Run("INSERT INTO expenses(note,amount,spent_at) VALUES(@p0,@p1,GETDATE())", note.Text.Trim(), amount);
            note.Clear();
            cost.Clear();
            to.Value = DateTime.Today;
            Refill();
        }

        private string Cells(DataGridViewRow row, string separator, Func<string, string> format)
        {
            return string.Join(separator, row.Cells.Cast<DataGridViewCell>().Where(c => c.Visible).Select(c => format(Convert.ToString(c.FormattedValue))));
        }

        private string Headers(string separator)
        {
            return string.Join(separator, grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).Select(c => c.HeaderText));
        }

        private string Ask(string filter, string extension)
        {
            using (var d = new SaveFileDialog { Filter = filter, FileName = view.Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd") + extension })
                return d.ShowDialog() == DialogResult.OK ? d.FileName : null;
        }

        // CSV file: opens directly in Excel
        private void ExportExcel()
        {
            string path = Ask("Excel CSV (*.csv)|*.csv", ".csv");
            if (path == null) return;
            // quote every cell, and stop text such as =... being run as a formula
            Func<string, string> quote = v => "\"" + (v.StartsWith("=") || v.StartsWith("+") || v.StartsWith("@") ? "'" + v : v).Replace("\"", "\"\"") + "\"";
            var text = new StringBuilder().AppendLine(Headers(","));
            foreach (DataGridViewRow row in grid.Rows) text.AppendLine(Cells(row, ",", quote));
            File.WriteAllText(path, text.ToString(), new UTF8Encoding(true));
            MessageBox.Show("Saved: " + path);
        }

        // uses the "Microsoft Print to PDF" printer that comes with Windows
        private void ExportPdf()
        {
            string path = Ask("PDF (*.pdf)|*.pdf", ".pdf");
            if (path == null) return;
            using (var doc = new PrintDocument())
            using (var font = new Font("Arial", 9))
            using (var head = new Font("Arial", 14, FontStyle.Bold))
            {
                doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                if (!doc.PrinterSettings.IsValid) { MessageBox.Show("The Microsoft Print to PDF printer is not installed."); return; }
                doc.PrinterSettings.PrintToFile = true;
                doc.PrinterSettings.PrintFileName = path;
                doc.DefaultPageSettings.Landscape = true;
                int next = 0;
                doc.BeginPrint += (s, e) => next = 0;
                doc.PrintPage += (s, e) =>
                {
                    var area = e.MarginBounds;
                    var columns = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
                    float width = (float)area.Width / columns.Count, y = area.Top;
                    e.Graphics.DrawString(view + "  (" + from.Value.ToString("d") + " - " + to.Value.ToString("d") + ")", head, Brushes.Black, area.Left, y);
                    y += 34;
                    for (int i = 0; i < columns.Count; i++) e.Graphics.DrawString(columns[i].HeaderText, font, Brushes.Brown, area.Left + i * width, y);
                    y += 22;
                    while (next < grid.Rows.Count && y < area.Bottom - 45)
                    {
                        for (int i = 0; i < columns.Count; i++)
                            e.Graphics.DrawString(Convert.ToString(grid.Rows[next].Cells[columns[i].Index].FormattedValue), font, Brushes.Black, new RectangleF(area.Left + i * width, y, width, 18));
                        y += 20;
                        next++;
                    }
                    e.HasMorePages = next < grid.Rows.Count;
                    if (!e.HasMorePages) e.Graphics.DrawString(summary.Text, font, Brushes.Black, area.Left, y + 10);
                };
                doc.Print();
                MessageBox.Show("Saved: " + path);
            }
        }

        private void Backup()
        {
            string path = Ask("Backup (*.bak)|*.bak", ".bak");
            if (path == null) return;
            string database;
            using (var c = new SqlConnection(AppPaths.ConnectionString)) { c.Open(); database = c.Database; }
            Db.Run("BACKUP DATABASE @p0 TO DISK = @p1 WITH INIT", database, path);
            MessageBox.Show("Backup saved: " + path);
        }
    }
}
