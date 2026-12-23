using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Cafe_Shop_Management_System
{
    public partial class RegisterForm : Form
    {
        SqlConnection connect = new SqlConnection(AppPaths.ConnectionString);
        public RegisterForm()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => AppNavigation.ExitIfLoginNotVisible();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void register_SignIn_Click(object sender, EventArgs e)
        {
            AppNavigation.ReturnToLogin(this);
        }

        private void register_showpassword_CheckedChanged(object sender, EventArgs e)
        {
            register_password.PasswordChar = register_showpassword.Checked ? '\0' : '*';
            register_confirmPassword.PasswordChar = register_showpassword.Checked ? '\0' : '*';
        }

        public bool emptyfields()
        {
            if(register_username.Text == "" || register_password.Text == "" || register_confirmPassword.Text == "")
            {
                //MessageBox.Show("Please fill all the fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
            else
            {
                return false;
            }
        }
        private void register_btnSIGNUP_Click(object sender, EventArgs e)
        {
            if(emptyfields())
            {
                MessageBox.Show("Please fill all the fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        connect.Open();
                        string SelectUsername = "SELECT username FROM users WHERE username = @username";
                        using (SqlCommand checkUsername = new SqlCommand(SelectUsername, connect))
                        {
                            checkUsername.Parameters.AddWithValue("@username", register_username.Text);

                            SqlDataAdapter adapter = new SqlDataAdapter(checkUsername);
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            if(dt.Rows.Count>=1)
                            {
                                string username = register_username.Text.Substring(0, 1).ToUpper() + register_username.Text.Substring(1);
                                MessageBox.Show($"Username '{username}' already exists. Please choose a different username.", "Username Exists", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else if(register_password.Text != register_confirmPassword.Text)
                            {
                                MessageBox.Show("Passwords do not match.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            else if (register_password.Text.Length < 8)
                            {
                                MessageBox.Show("Password must be at least 8 characters long.", "Password Too Short", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string InsertData = "INSERT INTO users (username, password,profile_image,role,status,date_register) VALUES (@username, @password, @profile_image, @role, @status, @date_register)";
                                DateTime today = DateTime.Today;

                                using (SqlCommand cmd = new SqlCommand(InsertData, connect))
                                {
                                    cmd.Parameters.AddWithValue("@username", register_username.Text);
                                    cmd.Parameters.AddWithValue("@password", register_password.Text);
                                    cmd.Parameters.AddWithValue("@profile_image", " ");
                                    cmd.Parameters.AddWithValue("@role", "Cashier");
                                    cmd.Parameters.AddWithValue("@status", "Active");
                                    cmd.Parameters.AddWithValue("@date_register", today);
                                    int rowsAffected = cmd.ExecuteNonQuery();
                                    if (rowsAffected > 0)
                                    {
                                        MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        AppNavigation.ReturnToLogin(this);
                                    }
                                }
                            }
                        }
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show("Connection failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }
                    
                }   
               
               
                
            }
        }
    }
}
