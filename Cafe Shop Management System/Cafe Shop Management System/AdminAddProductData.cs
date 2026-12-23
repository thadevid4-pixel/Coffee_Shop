using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Cafe_Shop_Management_System
{
    internal class AdminAddProductData
    {
        public int ID { set; get; }
        public string productId { set; get; }
        public string productName { set; get; }
        public string productType { set; get; }
        public string productStock { set; get; }
        public string productPrice { set; get; }
        public string productStatus { set; get; }
        public string productImage { set; get; }
        public string DateInsert { set; get; }
        public string DateUpdate { set; get; }

        public static string ConnectionString { get { return AppPaths.ConnectionString; } }

        public List<AdminAddProductData> listData()
        {
            List<AdminAddProductData> list = new List<AdminAddProductData>();
            try
            {
                using (SqlConnection connect = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM products", connect))
                {
                    connect.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new AdminAddProductData
                            {
                                ID = (int)reader["id"],
                                productId = reader["prod_id"].ToString(),
                                productName = reader["prod_name"].ToString(),
                                productType = reader["prod_type"].ToString(),
                                productStock = reader["prod_stock"].ToString(),
                                productPrice = reader["prod_price"].ToString(),
                                productStatus = reader["prod_status"].ToString(),
                                productImage = reader["prod_image"].ToString(),
                                DateInsert = reader["date_insert"].ToString(),
                                DateUpdate = reader["date_update"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load products : " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return list;
        }

        public List<AdminAddProductData> AvialableProductData()
        {
            List<AdminAddProductData> list = new List<AdminAddProductData>();
            try
            {
                using (SqlConnection connect = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM products WHERE prod_status = @status", connect))
                {
                    cmd.Parameters.AddWithValue("@status", "Available");
                    connect.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new AdminAddProductData
                            {
                                ID = (int)reader["id"],
                                productId = reader["prod_id"].ToString(),
                                productName = reader["prod_name"].ToString(),
                                productType = reader["prod_type"].ToString(),
                                productStock = reader["prod_stock"].ToString(),
                                productPrice = reader["prod_price"].ToString(),
                                //productStatus = reader["prod_status"].ToString(),
                        
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load available products : " + ex.Message,
                                "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                using (SqlConnection connect = new SqlConnection(ConnectionString))
                    connect.Close();
            }
            return list;
        }
    }
}