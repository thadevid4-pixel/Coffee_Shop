using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Cafe_Shop_Management_System
{
    public partial class Form1 : Form
    {
        SqlConnection connect = new SqlConnection(AppPaths.ConnectionString);
        public Form1()
        {
            InitializeComponent();
            Shown += (s, e) =>
            {
                try { Schema.Upgrade(); }
                catch (Exception ex) { MessageBox.Show("Database upgrade failed: " + ex.Message); }
            };
            // clear the password every time the login form is shown again (after Logout)
            this.VisibleChanged += (s, e) => { if (this.Visible) Form1_Password.Clear(); };
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_register_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please ask an Admin to create your account.");
        }

        private void Form1_ShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            Form1_Password.PasswordChar = Form1_ShowPassword.Checked ? '\0' : '*';
        }

        private int failed;
        private DateTime lockedUntil;

        public bool emptyfield()
        {
            if (Form1_Username.Text == "" || Form1_Password.Text == "")
            {               
                return true;
            }
            else
            {
                return false;
            }
        }
        private void FormbtnLOGIN_Click(object sender, EventArgs e)
        {
            if (emptyfield())
            {
                MessageBox.Show("Please fill all the fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (DateTime.Now < lockedUntil)
            {
                MessageBox.Show("Too many failed attempts. Try again in a few minutes.");
                return;
            }
            if (connect.State != ConnectionState.Closed) return;

            try
            {
                connect.Open();

                // Get Role in ONE query (only Active users)
                string userRole = null;
                string name = Form1_Username.Text.Trim(), typed = Form1_Password.Text.Trim();
                foreach (DataRow row in Db.Get("SELECT id, role, password FROM users WHERE username = @p0 AND status = 'Active'", name).Rows)
                {
                    string stored = row["password"].ToString();
                    if (!Security.Verify(typed, stored)) continue;
                    if (!stored.StartsWith("PBKDF2$")) Db.Run("UPDATE users SET password = @p0 WHERE id = @p1", Security.Hash(typed), row["id"]);
                    userRole = row["role"].ToString().Trim();
                    Session.Username = name;
                    Session.Role = userRole;
                    break;
                }
                if (userRole == null)
                {
                    if (++failed >= 5) { failed = 0; lockedUntil = DateTime.Now.AddMinutes(5); }
                    MessageBox.Show("Invalid username or password (or account is not Active).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                failed = 0;
                if (typed == "admin123")
                {
                    MessageBox.Show("You are using the default password. Please change it now.");
                    Rules.ChangePassword();
                    var now = Db.Get("SELECT password FROM users WHERE username = @p0", name);
                    if (Security.Verify("admin123", now.Rows[0][0].ToString())) return;
                }
                {
                    // Trim + ignore upper/lower case

                    if (userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Login Successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        new AdminMainForm().Show();
                        this.Hide();
                    }
                    else if (userRole.Equals("Cashier", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Login Successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        new CashierMainForm().Show();
                        this.Hide();
                    }
                    else
                    {
                        // Previously: nothing happened here (no else) -> form never opened
                        MessageBox.Show("Your role is '" + userRole + "'. Only Admin or Cashier can sign in. Ask an Admin to change your role.",
                                        "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection failed: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connect.Close();
            }
        }
    }
}
