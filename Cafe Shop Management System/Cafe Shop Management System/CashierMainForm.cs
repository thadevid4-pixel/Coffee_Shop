using System;
using System.Drawing;
using System.Windows.Forms;

namespace Cafe_Shop_Management_System
{
    public partial class CashierMainForm : Form
    {
        public CashierMainForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            // The pages (1108 x 743) were bigger than the area next to the side menu,
            // so the right side and the bottom were cut off.
            // Put them in a host panel: they show completely, and scroll bars appear
            // automatically if the window is made smaller than the page.
            Panel host = new Panel();
            host.Dock = DockStyle.Fill;
            host.AutoScroll = true;
            this.Controls.Add(host);
            host.BringToFront();   // keep Fill last in docking order (after the top + left panels)

            // first added = on top
            foreach (Control page in new Control[] { cashierOrderForm1, dashboard1, adminAddProducts1 })
            {
                host.Controls.Add(page);
                page.Location = new Point(0, 0);
            }
            cashierOrderForm1.Size = new Size(1108, 743);

            var customersPage = new CustomersPage { Size = new Size(1087, 713), Visible = false };
            host.Controls.Add(customersPage);
            Customers_btn.Click += (s, e) => ShowPage(customersPage);
            Adduser_btn.Visible = false;   // only Admins manage users
            Customers_btn.Top = Order_btn.Top;   // move up: no empty space
            Order_btn.Top = Adduser_btn.Top;
            label4.Text = Session.Username;
            Rules.AddPasswordLink(label4);
            ShowPage(cashierOrderForm1);
            dashboard_btn.Click += (s, e) => ShowPage(dashboard1);
            Order_btn.Click += (s, e) => ShowPage(cashierOrderForm1);

            label2.Click += (s, e) => ExitApp();      // the "X" label
            Logout_CashierMainForm.Click += (s, e) => Logout();

            this.FormClosed += (s, e) => AppNavigation.ExitIfLoginNotVisible();
        }

        private void ShowPage(Control page)
        {
            cashierOrderForm1.Visible = (page == cashierOrderForm1);
            dashboard1.Visible = (page == dashboard1);
            adminAddProducts1.Visible = (page == adminAddProducts1);
            foreach (Control c in page.Parent.Controls) c.Visible = (c == page);
            page.BringToFront();
        }

        private void ExitApp()
        {
            DialogResult result = MessageBox.Show("Are you sure want to exit?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Logout()
        {
            DialogResult check = MessageBox.Show("Are you sure you want to Sign out?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (check == DialogResult.Yes)
            {
                AppNavigation.ReturnToLogin(this);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void adminAddProducts1_Load(object sender, EventArgs e)
        {

        }
    }
}
