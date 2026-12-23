using System;
using System.Windows.Forms;

namespace Cafe_Shop_Management_System
{
    public partial class AdminMainForm : Form
    {
        // Dashboard is a UserControl: it must live INSIDE this form (in panel3),
        // it can not be opened with .Show() like a Form.
        private Dashboard dashboard1 = new Dashboard();

        public AdminMainForm()
        {
            InitializeComponent();

            panel3.Controls.Add(dashboard1);

            // sidebar buttons (button2/button3 had no Click handler before)
            button2.Click += (s, e) => ShowPage(adminAddUsers1);     // Add Users
            button3.Click += (s, e) => ShowPage(adminAddProducts1);  // Add Product

            // closing this window in any other way must stop the application
            this.FormClosed += (s, e) => AppNavigation.ExitIfLoginNotVisible();

            var customersPage = new CustomersPage { Visible = false };
            panel3.Controls.Add(customersPage);
            button4.Text = "Customers";
            button4.Click += (s, e) => ShowPage(customersPage);
            label4.Text = Session.Username;
            var reports = new ReportsPage { Visible = false };
            panel3.Controls.Add(reports);
            var reportsButton = new Button { Text = "Reports", Size = button4.Size, Location = new System.Drawing.Point(button4.Left, button4.Bottom + 20),
                FlatStyle = button4.FlatStyle, Font = button4.Font, ForeColor = button4.ForeColor, BackColor = button4.BackColor };
            reportsButton.Click += (s, e) => ShowPage(reports);
            button4.Parent.Controls.Add(reportsButton);
            var suppliers = new SuppliersPage { Visible = false };
            panel3.Controls.Add(suppliers);
            var suppliersButton = new Button { Text = "Suppliers", Size = button4.Size, Location = new System.Drawing.Point(button4.Left, reportsButton.Bottom + 20),
                FlatStyle = button4.FlatStyle, Font = button4.Font, ForeColor = button4.ForeColor, BackColor = button4.BackColor };
            suppliersButton.Click += (s, e) => ShowPage(suppliers);
            button4.Parent.Controls.Add(suppliersButton);
            Rules.AddPasswordLink(label4);
            Shown += (s, e) =>
            {
                try { Db.WarnLowStock(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };
            ShowPage(dashboard1);
        }

        // Show one page and hide the others
        private void ShowPage(Control page)
        {
            dashboard1.Visible = (page == dashboard1);
            adminAddUsers1.Visible = (page == adminAddUsers1);
            adminAddProducts1.Visible = (page == adminAddProducts1);

            foreach (Control c in panel3.Controls)
                if (c is CustomersPage || c is ReportsPage || c is SuppliersPage) c.Visible = (c == page);
            page.Visible = true;
            page.Dock = DockStyle.Fill;
            page.BringToFront();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure want to exit?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure you want to Sign out?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (check == DialogResult.Yes)
            {
                AppNavigation.ReturnToLogin(this);
            }
        }

        private void adminAddUsers1_Load(object sender, EventArgs e) { }

        private void adminAddProducts1_Load(object sender, EventArgs e) { }

        // Dashboard button
        private void button1_Click(object sender, EventArgs e)
        {
            ShowPage(dashboard1);
        }

        // Kept so the file still compiles if a newer designer has a "btn_addcashier" button
        private void btn_addcashier_Click(object sender, EventArgs e)
        {
            ShowPage(adminAddUsers1);
        }
    }
}
