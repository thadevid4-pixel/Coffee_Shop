using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Cafe_Shop_Management_System
{
    internal static class Schema
    {
        public static void Upgrade()
        {
            AppPaths.EnsureDatabase();
            // back up once, before the first structure change; if this fails nothing is changed
            if (Db.Get("SELECT OBJECT_ID('customers','U')").Rows[0][0] == DBNull.Value)
            {
                Directory.CreateDirectory(AppPaths.UsersDirectory);
                string database;
                using (var c = new SqlConnection(AppPaths.ConnectionString)) { c.Open(); database = c.Database; }
                Db.Run("BACKUP DATABASE @p0 TO DISK = @p1", database, Path.Combine(AppPaths.UsersDirectory, "before_upgrade.bak"));
            }
            Store.EnsureTables();
            var problems = new List<string>();
            foreach (string sql in new[] {
                "IF OBJECT_ID('customers','U') IS NULL CREATE TABLE customers(id INT IDENTITY PRIMARY KEY, name NVARCHAR(100) NOT NULL, phone NVARCHAR(30), address NVARCHAR(250))",
                "IF OBJECT_ID('suppliers','U') IS NULL CREATE TABLE suppliers(id INT IDENTITY PRIMARY KEY, name NVARCHAR(100) NOT NULL, phone NVARCHAR(30), address NVARCHAR(250))",
                "IF COL_LENGTH('orders','customer_id') IS NULL ALTER TABLE orders ADD customer_id INT NULL CONSTRAINT FK_orders_customers REFERENCES customers(id)",
                "IF COL_LENGTH('products','supplier_id') IS NULL ALTER TABLE products ADD supplier_id INT NULL CONSTRAINT FK_products_suppliers REFERENCES suppliers(id) ON DELETE SET NULL",
                "IF OBJECT_ID('FK_items_orders') IS NULL ALTER TABLE order_items ADD CONSTRAINT FK_items_orders FOREIGN KEY(order_id) REFERENCES orders(id)",
                "IF COL_LENGTH('users','username') = -1 ALTER TABLE users ALTER COLUMN username NVARCHAR(100)",
                "IF COL_LENGTH('products','prod_id') = -1 ALTER TABLE products ALTER COLUMN prod_id VARCHAR(100)",
                "IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_users_username') CREATE UNIQUE INDEX UX_users_username ON users(username) WHERE username IS NOT NULL",
                "IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_products_prod_id') CREATE UNIQUE INDEX UX_products_prod_id ON products(prod_id) WHERE prod_id IS NOT NULL",
                "IF OBJECT_ID('CK_products_values') IS NULL ALTER TABLE products ADD CONSTRAINT CK_products_values CHECK (prod_stock >= 0 AND prod_price >= 0)" })
            {
                try { Db.Run("SET ANSI_NULLS, QUOTED_IDENTIFIER, ANSI_PADDING, ANSI_WARNINGS ON; " + sql); }
                catch (SqlException ex) { problems.Add(ex.Message); }
            }
            foreach (string column in new[] { "date_insert", "date_update" })
                Db.Run("IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('products') AND name = '" + column + "' AND system_type_id = 40) ALTER TABLE products ALTER COLUMN " + column + " DATETIME");
            // hash every remaining plain-text password
            foreach (DataRow r in Db.Get("SELECT id, password FROM users WHERE password IS NOT NULL AND password NOT LIKE 'PBKDF2$%'").Rows)
                Db.Run("UPDATE users SET password = @p0 WHERE id = @p1", Security.Hash(r["password"].ToString().Trim()), r["id"]);
            if (problems.Count > 0) MessageBox.Show(string.Join("\n", problems), "Database upgrade: please check");
        }
    }

    internal static class Rules
    {
        public static bool Valid(string username, string password)
        {
            if (!Regex.IsMatch(username, @"^[\p{L}\p{M}0-9_.\-]{3,50}$"))
                MessageBox.Show("Username: 3-50 letters, numbers, _ . or - (no spaces).");
            else if (!password.StartsWith("PBKDF2$") && password.Length < 8)
                MessageBox.Show("Password must be at least 8 characters.");
            else return true;
            return false;
        }

        public static void ChangePassword()
        {
            using (var f = new Form { Text = "Change Password", ClientSize = new Size(360, 340), BackColor = Color.White, Font = new Font("Segoe UI", 10), StartPosition = FormStartPosition.CenterScreen, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
            {
                var boxes = new TextBox[3];
                var teal = Color.FromArgb(8, 99, 102);
                f.Controls.Add(new Label { Text = "Change Password", BackColor = teal, ForeColor = Color.White, Font = new Font("Segoe UI", 15, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter, Bounds = new Rectangle(0, 0, 360, 60) });
                string[] captions = { "Current password", "New password (8+ characters)", "Confirm new password" };
                for (int i = 0; i < 3; i++)
                {
                    f.Controls.Add(new Label { Text = captions[i], Location = new Point(30, 74 + i * 62), AutoSize = true });
                    f.Controls.Add(boxes[i] = new TextBox { Location = new Point(30, 97 + i * 62), Width = 300, UseSystemPasswordChar = true });
                }
                var save = new Button { Text = "SAVE", Bounds = new Rectangle(30, 276, 300, 42), BackColor = teal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                f.Controls.Add(save);
                f.AcceptButton = save;
                save.Click += (s, e) =>
                {
                    var t = Db.Get("SELECT password FROM users WHERE username = @p0", Session.Username);
                    string next = boxes[1].Text.Trim();
                    if (t.Rows.Count != 1 || !Security.Verify(boxes[0].Text.Trim(), t.Rows[0][0].ToString())) MessageBox.Show("Current password is wrong.");
                    else if (next.Length < 8 || next.StartsWith("PBKDF2$") || next == "admin123" || next != boxes[2].Text.Trim()) MessageBox.Show("New password needs 8+ characters, and both entries must match.");
                    else
                    {
                        Db.Run("UPDATE users SET password = @p0 WHERE username = @p1", Security.Hash(next), Session.Username);
                        MessageBox.Show("Password changed.");
                        f.Close();
                    }
                };
                f.ShowDialog();
            }
        }

        public static void AddPasswordLink(Label under)
        {
            var link = new LinkLabel { Text = "Change password", AutoSize = true, LinkColor = Color.White, BackColor = Color.Transparent, Location = new Point(under.Left - 75, under.Bottom + 4) };
            link.Click += (s, e) => ChangePassword();
            under.Parent.Controls.Add(link);
            link.BringToFront();
        }
    }

    // list, add, edit and delete for customers and suppliers
    internal class ContactsPage : UserControl
    {
        private readonly string table;
        private readonly DataGridView grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        protected readonly FlowLayoutPanel bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        private readonly TextBox[] boxes = new TextBox[3];
        private int id;

        protected ContactsPage(string tableName)
        {
            table = tableName;
            ForeColor = Color.Black;
            string[] captions = { "Name", "Phone", "Address" };
            for (int i = 0; i < 3; i++)
            {
                bar.Controls.Add(new Label { Text = captions[i], AutoSize = true });
                bar.Controls.Add(boxes[i] = new TextBox { Width = i == 2 ? 220 : 130, MaxLength = i == 1 ? 30 : 100 });
            }
            Button("Add", () => Save(false));
            Button("Update", () => Save(true));
            Button("Delete", Delete);
            Button("Clear", Reload);
            grid.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = grid.Rows[e.RowIndex];
                id = Convert.ToInt32(row.Cells[0].Value);
                for (int i = 0; i < 3; i++) boxes[i].Text = Convert.ToString(row.Cells[i + 1].Value);
            };
            Controls.Add(grid);
            Controls.Add(bar);
            VisibleChanged += (s, e) => { if (Visible) Try(Reload); };
        }

        protected void Button(string text, Action action)
        {
            var b = new Button { Text = text, AutoSize = true };
            b.Click += (s, e) => Try(action);
            bar.Controls.Add(b);
        }

        private static void Try(Action action)
        {
            try { action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        }

        protected virtual void Reload()
        {
            id = 0;
            foreach (var box in boxes) box.Clear();
            grid.DataSource = Db.Get("SELECT id AS [ID], name AS [Name], phone AS [Phone], address AS [Address] FROM " + table + " ORDER BY name");
            GridHelper.Setup(grid, new string[0], new string[0]);
        }

        protected int SelectedId { get { return id; } }

        private void Save(bool update)
        {
            if (boxes[0].Text.Trim() == "" || (update && id == 0)) { MessageBox.Show(update ? "Select a row and enter a name." : "Enter a name."); return; }
            Db.Run(update ? "UPDATE " + table + " SET name=@p0, phone=@p1, address=@p2 WHERE id=@p3"
                          : "INSERT INTO " + table + "(name,phone,address) VALUES(@p0,@p1,@p2)",
                   boxes[0].Text.Trim(), boxes[1].Text.Trim(), boxes[2].Text.Trim(), id);
            Reload();
        }

        private void Delete()
        {
            if (id == 0 || MessageBox.Show("Delete the selected record?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (table == "customers" && Db.Get("SELECT id FROM orders WHERE customer_id = @p0", id).Rows.Count > 0)
            { MessageBox.Show("This customer has orders, so it cannot be deleted."); return; }
            Db.Run("DELETE FROM " + table + " WHERE id=@p0", id);
            Reload();
        }
    }

    internal class CustomersPage : ContactsPage
    {
        public CustomersPage() : base("customers") { }
    }

    internal class SuppliersPage : ContactsPage
    {
        private readonly ComboBox product = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };

        public SuppliersPage() : base("suppliers")
        {
            bar.Controls.Add(product);
            Button("Link product to supplier", () =>
            {
                var row = product.SelectedItem as DataRowView;
                if (SelectedId == 0 || row == null) { MessageBox.Show("Select a supplier and a product."); return; }
                Db.Run("UPDATE products SET supplier_id = @p0 WHERE id = @p1", SelectedId, row["id"]);
                Reload();
            });
        }

        protected override void Reload()
        {
            base.Reload();
            product.DisplayMember = "label";
            product.DataSource = Db.Get("SELECT p.id, p.prod_name + ISNULL(N' - ' + s.name, '') AS label FROM products p LEFT JOIN suppliers s ON s.id = p.supplier_id");
        }
    }
}
