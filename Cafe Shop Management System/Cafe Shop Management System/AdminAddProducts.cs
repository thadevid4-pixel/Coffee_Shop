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
    public partial class AdminAddProducts : UserControl
    {
        SqlConnection connect = new SqlConnection(AppPaths.ConnectionString);
        private readonly bool LicenseManagerIsRuntime;

        public AdminAddProducts()
        {
            InitializeComponent();
            // show the new stock after sales
            VisibleChanged += (s, e) => { if (Visible && LicenseManagerIsRuntime) displayData(); };
            LicenseManagerIsRuntime = System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime;
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                try { displayData(); }
                catch (Exception ex) { MessageBox.Show("Cannot load products: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        // the picture the admin imported (and still has to be copied into Product_Directory)
        private string _newImageFile = null;

        public bool emptyField()
        {
            if (AdminAddProducts_id.Text == "" || AdminAddProducts_name.Text == "" || AdminAddProducts_type.SelectedIndex == -1 || AdminAddProducts_stock.Text == "" || AdminAddProducts_price.Text == "" || AdminAddProducts_status.SelectedIndex == -1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // Creates the table only when it does not exist; existing data is never touched.
        private void CreateProductsTableIfMissing()
        {
            string sql = @"IF OBJECT_ID('products', 'U') IS NULL
                CREATE TABLE products(
                    id INT PRIMARY KEY IDENTITY(1,1),
                    prod_id VARCHAR(MAX) NULL,
                    prod_name VARCHAR(MAX) NULL,
                    prod_type VARCHAR(MAX) NULL,
                    prod_stock INT NULL,
                    prod_price FLOAT NULL,
                    prod_status VARCHAR(MAX) NULL,
                    prod_image VARCHAR(MAX) NULL,
                    date_insert DATE NULL,
                    date_update DATE NULL,
                    date_delete DATE NULL)";
            using (SqlCommand cmd = new SqlCommand(sql, connect))
            {
                cmd.ExecuteNonQuery();
            }
        }

        public void displayData()
        {
            AdminAddProductData productData = new AdminAddProductData();
            List<AdminAddProductData> listData = productData.listData();
            dataGridView1.DataSource = listData;
            GridHelper.Setup(dataGridView1,
                new[] { "ID=ID", "productId=Product ID", "productName=Name", "productType=Type", "productStock=Stock", "productPrice=Price",
                        "productStatus=Status", "productImage=Image", "DateInsert=Date Insert", "DateUpdate=Date Update" },
                new string[0]);

        }
        private void AdminAddProducts_btnAdd_Click(object sender, EventArgs e)
        {
            if (emptyField())
            {
                MessageBox.Show("All fields are require to be filled.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    int stock;
                    double price;
                    if (!int.TryParse(AdminAddProducts_stock.Text.Trim(), out stock) || stock < 0 ||
                        !double.TryParse(AdminAddProducts_price.Text.Trim(), out price) || price < 0)
                    {
                        MessageBox.Show("Stock must be a whole number and price must be a number (0 or more).", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (string.IsNullOrEmpty(_newImageFile))
                    {
                        MessageBox.Show("Please import a product image first.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    connect.Open();
                    CreateProductsTableIfMissing();

                    string selectProdID = "SELECT * FROM products WHERE prod_id = @prodID";


                    using (SqlCommand selectPID = new SqlCommand(selectProdID, connect))
                    {
                        selectPID.Parameters.AddWithValue("@prodID", AdminAddProducts_id.Text);
                        SqlDataAdapter adapter = new SqlDataAdapter(selectPID);
                        DataTable table = new DataTable();
                        adapter.Fill(table);


                        if (table.Rows.Count >= 1)
                        {
                            MessageBox.Show("Product ID : " + AdminAddProducts_id.Text + " is taken already.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            string insertData = "INSERT INTO products (prod_id,prod_name,prod_type,prod_stock,prod_price,prod_image,prod_status,date_insert) VALUES (@prodID,@prodName,@prodType,@prodStock,@prodPrice,@prodImage,@prodStatus,@dateInsert)";

                            DateTime today = DateTime.Now;

                            string path = Path.Combine(AppPaths.ProductDirectory, AdminAddProducts_id.Text.Trim() + ".jpg");

                            string directoryPath = Path.GetDirectoryName(path);

                            if (!Directory.Exists(directoryPath))
                            {
                                Directory.CreateDirectory(directoryPath);
                            }

                            if (!AppPaths.SameFile(_newImageFile, path)) File.Copy(_newImageFile, path, true);
                            using (SqlCommand cmd = new SqlCommand(insertData, connect))
                            {
                                cmd.Parameters.AddWithValue("@prodID", AdminAddProducts_id.Text.Trim());
                                cmd.Parameters.AddWithValue("@prodName", AdminAddProducts_name.Text.Trim());
                                cmd.Parameters.AddWithValue("@prodType", AdminAddProducts_type.Text.Trim());
                                cmd.Parameters.AddWithValue("@prodStock", stock);
                                cmd.Parameters.AddWithValue("@prodPrice", price);
                                cmd.Parameters.AddWithValue("@prodImage", path);
                                cmd.Parameters.AddWithValue("@prodStatus", AdminAddProducts_status.Text.Trim());
                                cmd.Parameters.AddWithValue("@dateInsert", today);

                                int rowsAffected = cmd.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Product ID : " + AdminAddProducts_id.Text + " has been added successfully.", "Success Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    AdminAddProducts_id.Clear();
                                    AdminAddProducts_name.Clear();
                                    AdminAddProducts_type.SelectedIndex = -1;
                                    AdminAddProducts_stock.Clear();
                                    AdminAddProducts_price.Clear();
                                    AdminAddProducts_status.SelectedIndex = -1;
                                    clearFields();
                                    displayData();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not add the product : " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }
            }
        }

        private void AdminAddProducts_import_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        Image img = AppPaths.LoadImageFile(dialog.FileName);
                        if (img == null)
                        {
                            MessageBox.Show("This file is not a valid image.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        AdminAddProducts_image.ImageLocation = null;
                        AdminAddProducts_image.Image = img;
                        _newImageFile = dialog.FileName;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void clearFields()
        {
            AdminAddProducts_id.Clear();
            AdminAddProducts_name.Clear();
            AdminAddProducts_type.SelectedIndex = -1;
            AdminAddProducts_stock.Clear();
            AdminAddProducts_price.Clear();
            AdminAddProducts_status.SelectedIndex = -1;
            AdminAddProducts_image.ImageLocation = null;
            AdminAddProducts_image.Image = null;
            _newImageFile = null;
        }

        private void AdminAddProducts_btnClear_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                AdminAddProducts_id.Text = row.Cells[1].Value.ToString();
                AdminAddProducts_name.Text = row.Cells[2].Value.ToString();
                AdminAddProducts_type.Text = row.Cells[3].Value.ToString();
                AdminAddProducts_stock.Text = row.Cells[4].Value.ToString();
                AdminAddProducts_price.Text = row.Cells[5].Value.ToString();
                AdminAddProducts_status.Text = row.Cells[6].Value.ToString();
                // do NOT set ImageLocation here: it tries to load the old (missing) path and shows a red X
                _newImageFile = null;
                AdminAddProducts_image.ImageLocation = null;
                AdminAddProducts_image.Image = AppPaths.LoadImage(
                    Convert.ToString(row.Cells[7].Value), AppPaths.ProductDirectory);
            }
        }

        private void AdminAddProducts_btnUpdate_Click(object sender, EventArgs e)
        {
            if (emptyField())
            {
                MessageBox.Show("All fields are require to be filled.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult check = MessageBox.Show("Are you sure you want to update this product?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (check != DialogResult.Yes) return;

            if (connect.State == ConnectionState.Open) return;

            try
            {
                connect.Open();

                // The old code never updated the picture: the SQL had no prod_image column.
                string imageSql = "";
                string newPath = null;
                if (_newImageFile != null)
                {
                    newPath = Path.Combine(AppPaths.ProductDirectory, AdminAddProducts_id.Text.Trim() + ".jpg");
                    Directory.CreateDirectory(AppPaths.ProductDirectory);
                    if (!AppPaths.SameFile(_newImageFile, newPath)) File.Copy(_newImageFile, newPath, true);
                    imageSql = ", prod_image=@prodImage";
                }

                string updateData = "UPDATE products SET prod_name=@prodName, prod_type=@prodType, prod_stock=@prodStock, prod_price=@prodPrice, prod_status=@prodStatus" + imageSql + ", date_update=@dateUpdate WHERE prod_id=@prodID";

                using (SqlCommand cmd = new SqlCommand(updateData, connect))
                {
                    cmd.Parameters.AddWithValue("@prodID", AdminAddProducts_id.Text.Trim());
                    cmd.Parameters.AddWithValue("@prodName", AdminAddProducts_name.Text.Trim());
                    cmd.Parameters.AddWithValue("@prodType", AdminAddProducts_type.Text.Trim());
                    cmd.Parameters.AddWithValue("@prodStock", AdminAddProducts_stock.Text.Trim());
                    cmd.Parameters.AddWithValue("@prodPrice", AdminAddProducts_price.Text.Trim());
                    cmd.Parameters.AddWithValue("@prodStatus", AdminAddProducts_status.Text.Trim());
                    cmd.Parameters.AddWithValue("@dateUpdate", DateTime.Now);
                    if (newPath != null) cmd.Parameters.AddWithValue("@prodImage", newPath);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Product ID : " + AdminAddProducts_id.Text + " has been updated successfully.", "Success Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        clearFields();
                        displayData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update the product : " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connect.Close();
            }
        }

        private void AdminAddProducts_btnDelete_Click(object sender, EventArgs e)
        {
            if (emptyField())
            {
                MessageBox.Show("Please select a product in the table first.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult check = MessageBox.Show("Are you sure you want to delete this product?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (check != DialogResult.Yes) return;

            if (connect.State == ConnectionState.Open) return;

            try
            {
                connect.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM products WHERE prod_id = @prodID", connect))
                {
                    cmd.Parameters.AddWithValue("@prodID", AdminAddProducts_id.Text.Trim());
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Product ID : " + AdminAddProducts_id.Text + " has been deleted.", "Success Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        clearFields();
                        displayData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the product : " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connect.Close();
            }
        }
    }
}