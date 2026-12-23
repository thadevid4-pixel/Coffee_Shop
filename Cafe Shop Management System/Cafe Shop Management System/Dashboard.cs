using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cafe_Shop_Management_System
{
    public partial class Dashboard : UserControl
    {
        private static Label AddValue(Control card)
        {
            var label = new Label { AutoSize = true, Location = new Point(107, 75), Font = new Font("Arial Rounded MT Bold", 16F), Text = "0" };
            card.Controls.Add(label);
            label.ForeColor = card.Controls[0].ForeColor;
            label.BringToFront();
            return label;
        }

        public Dashboard()
        {
            InitializeComponent();
            var cashiers = AddValue(panel3);
            var customers = AddValue(panel5);
            var today = AddValue(panel6);
            var income = AddValue(panel4);
            var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, BackgroundColor = Color.White };
            panel2.Controls.Add(grid);

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            VisibleChanged += (s, e) =>
            {
                if (!Visible) return;
                try
                {
                    Store.EnsureTables();
                    DataRow r = Store.Query(@"SELECT
                        (SELECT COUNT(*) FROM users WHERE role = 'Cashier' AND status = 'Active') AS cashiers,
                        (SELECT COUNT(*) FROM customers) AS customers,
                        (SELECT ISNULL(SUM(total),0) FROM orders WHERE cancelled = 0 AND CAST(order_date AS DATE) = CAST(GETDATE() AS DATE)) AS today,
                        (SELECT ISNULL(SUM(total),0) FROM orders WHERE cancelled = 0) AS income").Rows[0];
                    cashiers.Text = r["cashiers"].ToString();
                    customers.Text = r["customers"].ToString();
                    today.Text = "$" + Convert.ToDecimal(r["today"]).ToString("0.00");
                    income.Text = "$" + Convert.ToDecimal(r["income"]).ToString("0.00");
                    grid.DataSource = Store.Query("SELECT id AS [Order No], cashier AS Cashier, total AS [Total ($)], order_date AS [Date] FROM orders WHERE cancelled = 0 AND CAST(order_date AS DATE) = CAST(GETDATE() AS DATE) ORDER BY id DESC");
                    GridHelper.Setup(grid, new string[0], new string[0]);
                }
                catch (Exception ex) { MessageBox.Show("Cannot load dashboard: " + ex.Message); }
            };
        }
    }
}
