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
using System.IO;

namespace Cafe_Shop_Management_System
{
    public partial class AdminAddUsers : UserControl
    {
        SqlConnection connect = new SqlConnection(AppPaths.ConnectionString);
        public AdminAddUsers()
        {
            InitializeComponent();
            password.UseSystemPasswordChar = true;
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                try { displayAddUsersData(); }
                catch (Exception ex) { MessageBox.Show("Cannot load users: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
        public void displayAddUsersData()
        {
            AdminAddUserData userData = new AdminAddUserData();
            List<AdminAddUserData> listData = userData.listData();
            dataGridView1.DataSource = listData;
            GridHelper.Setup(dataGridView1,
                new[] { "ID=ID", "Username=Username", "Password=Password", "Role=Role", "Status=Status", "image=Image", "DateRegistered=Date Registered" },
                new[] { "Password" });

        }

        // the picture the admin imported (and still has to be copied into Users_Directory)
        private string _newImageFile = null;

        // text fields only: used by Update and Delete
        public bool emptyTextFields()
        {
            return username.Text == "" || password.Text == "" || status.Text == "" || role.Text == "";
        }

        // used by Add: text fields AND an imported picture
        public bool emptyfields()
        {
            return emptyTextFields() || _newImageFile == null;
        }
        private void AdminAddUser_btnAdd_Click(object sender, EventArgs e)
        {
            if (username.Text != "" && password.Text != "" && !Rules.Valid(username.Text.Trim(), password.Text.Trim())) return;
            if(emptyfields())
            {
                MessageBox.Show("All fields are required to be filled (including the picture: click Import).","Error Message",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            else
            {
                if(connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        connect.Open();
                        string selectUsern = "SELECT * FROM users WHERE username = @usern";
                        using (SqlCommand checkUsern = new SqlCommand(selectUsern, connect))
                        {
                            checkUsern.Parameters.AddWithValue("@usern", username.Text.Trim());

                            SqlDataAdapter adapter = new SqlDataAdapter(checkUsern);
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            if(table.Rows.Count >= 1)
                            {
                                string usern = username.Text.Substring(0, 1).ToUpper()+ username.Text.Substring(1).ToUpper();

                                MessageBox.Show(usern+"is already taken","Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string insertData = "INSERT INTO users (username,password,profile_image,role,status,date_register)"+"VALUES (@usern,@pass,@image,@role,@status,@date)";
                                DateTime today = DateTime.Today;

                                string path = Path.Combine(AppPaths.UsersDirectory, username.Text.Trim() + ".jpg");
                                string directoryPath = Path.GetDirectoryName(path);


                                if(!Directory.Exists(directoryPath))
                                {
                                    Directory.CreateDirectory(directoryPath);

                                }

                                if (!AppPaths.SameFile(_newImageFile, path)) File.Copy(_newImageFile, path, true);
                                    
                                
                                using (SqlCommand cmd = new SqlCommand(insertData,connect))
                                {
                                    cmd.Parameters.AddWithValue("@usern",username.Text.Trim());
                                    cmd.Parameters.AddWithValue("@pass", Security.Hash(password.Text.Trim()));
                                    cmd.Parameters.AddWithValue("@image",path);
                                    cmd.Parameters.AddWithValue("@role", role.Text.Trim());
                                    cmd.Parameters.AddWithValue("@status", status.Text.Trim());
                                    cmd.Parameters.AddWithValue("@date", today);

                                    cmd.ExecuteNonQuery();
                                    clearFields();
                                    MessageBox.Show("Added Successfully!","Information Message",MessageBoxButtons.OK,MessageBoxIcon.Information);

                                    displayAddUsersData();
                                }
                            }
                        }

                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show("Connection failed : "+ex,"Error Message",MessageBoxButtons.OK,MessageBoxIcon.Error); 
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
            }    
        }

        private void Import_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    // the old filter was malformed ("...*png|*.jpg;*.png)"), so .png files were not listed
                    dialog.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        Image img = AppPaths.LoadImageFile(dialog.FileName);
                        if (img == null)
                        {
                            MessageBox.Show("This file is not a valid image.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        image.ImageLocation = null;
                        image.Image = img;
                        _newImageFile = dialog.FileName;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int id = 0;

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
 
            if (e.RowIndex < 0) return;   // clicking the header row crashed before
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            id = (int)row.Cells[0].Value;
            username.Text = row.Cells[1].Value.ToString();
            password.Text = row.Cells[2].Value.ToString();
            role.Text = row.Cells[3].Value.ToString();
            status.Text = row.Cells[4].Value.ToString();

            _newImageFile = null;
            image.ImageLocation = null;
            image.Image = AppPaths.LoadImage(Convert.ToString(row.Cells[5].Value), AppPaths.UsersDirectory);
        }

        private void AdminAddUser_btnUpdate_Click(object sender, EventArgs e)
        {
            if (username.Text != "" && password.Text != "" && !Rules.Valid(username.Text.Trim(), password.Text.Trim())) return;
            if (emptyTextFields())
            {
                MessageBox.Show("All fields are require to be filled.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (id == 0)
            {
                MessageBox.Show("Please select a user in the table first.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string current = CurrentName();
            if (Db.Get("SELECT id FROM users WHERE username = @p0 AND id <> @p1", username.Text.Trim(), id).Rows.Count > 0)
            { MessageBox.Show("That username is already taken."); return; }
            if (IsMe(current) && (!IsMe(username.Text.Trim()) || role.Text != "Admin" || status.Text != "Active"))
            { MessageBox.Show("You cannot rename, demote or deactivate your own account."); return; }

            DialogResult result = MessageBox.Show("Are you sure want to update username : " + username.Text.Trim() + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            if (connect.State == ConnectionState.Open) return;

            try
            {
                connect.Open();

                // The old code never updated the picture: the SQL had no profile_image column.
                string imageSql = "";
                string newPath = null;
                if (_newImageFile != null)
                {
                    newPath = Path.Combine(AppPaths.UsersDirectory, username.Text.Trim() + ".jpg");
                    Directory.CreateDirectory(AppPaths.UsersDirectory);
                    if (!AppPaths.SameFile(_newImageFile, newPath)) File.Copy(_newImageFile, newPath, true);
                    imageSql = ",profile_image = @image";
                }

                string updateData = "UPDATE users SET username = @usern,password = @pass,role = @role ,status = @status" + imageSql + " WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(updateData, connect))
                {
                    cmd.Parameters.AddWithValue("@usern", username.Text.Trim());
                    cmd.Parameters.AddWithValue("@pass", Security.Hash(password.Text.Trim()));
                    cmd.Parameters.AddWithValue("@role", role.Text.Trim());
                    cmd.Parameters.AddWithValue("@status", status.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", id);
                    if (newPath != null) cmd.Parameters.AddWithValue("@image", newPath);

                    cmd.ExecuteNonQuery();
                }

                clearFields();
                MessageBox.Show("Updated Successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                displayAddUsersData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed : " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connect.Close();
            }
        }
        private string CurrentName()
        {
            var t = Db.Get("SELECT username FROM users WHERE id = @p0", id);
            return t.Rows.Count == 0 ? "" : t.Rows[0][0].ToString();
        }

        private static bool IsMe(string name)
        {
            return string.Equals(name, Session.Username, StringComparison.OrdinalIgnoreCase);
        }

        public void clearFields()
        {
            username.Text = "";
            password.Text = "";
            role.SelectedIndex = -1;
            status.SelectedIndex = -1;
            image.ImageLocation = null;
            image.Image = null;
            _newImageFile = null;
            id = 0;
        }

        private void AdminAddUser_btnClear_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void AdminAddUser_btnDelete_Click(object sender, EventArgs e)
        {
            if (id == 0 || emptyTextFields())
            {
                MessageBox.Show("Please select a user in the table first.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (IsMe(CurrentName())) { MessageBox.Show("You cannot delete your own account."); return; }

            DialogResult result = MessageBox.Show("Are you sure want to Delete username : " + username.Text.Trim() + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            if (connect.State == ConnectionState.Open) return;

            try
            {
                connect.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM users WHERE id = @id", connect))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                clearFields();
                MessageBox.Show("Deleted Successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                displayAddUsersData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed : " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connect.Close();
            }
        }
    }
}
