using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Cafe_Shop_Management_System
{
    class AdminAddUserData
    {
        SqlConnection connect = new SqlConnection(AppPaths.ConnectionString);
        public int ID { set; get; }
        public string Username { set; get; }
        public string Password { set; get; }
        public string Role { set; get; }
        public string Status { set; get; }
        public string image { set; get; }
        public string DateRegistered { set; get; }



        public List<AdminAddUserData> listData()
        {
            List<AdminAddUserData> listData = new List<AdminAddUserData>();
            if (connect.State != ConnectionState.Open)
            {
                try
                {
                    connect.Open();

                    string selectData = "SELECT * FROM users";
                    using (SqlCommand cmd = new SqlCommand(selectData,connect))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        while(reader.Read())
                        {
                            AdminAddUserData userData = new AdminAddUserData();
                            userData.ID = (int)reader["id"];
                            userData.Username = reader["username"].ToString();
                            userData.Password = reader["password"].ToString();
                            userData.Role = reader["role"].ToString();
                            userData.Status = reader["status"].ToString();
                            userData.image = reader["profile_image"].ToString();
                            userData.DateRegistered = reader["date_register"].ToString();

                            listData.Add(userData);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Connect failed" + ex);
                }
                finally
                {
                    connect.Close();
                }
            }
            return listData;
        }
    }
}

