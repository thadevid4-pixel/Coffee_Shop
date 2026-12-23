using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Cafe_Shop_Management_System
{
    internal static class Session { public static string Username = "";
        public static string Role = "";
        public static object CustomerId; }

    public class CartItem
    {
        public string ProductId { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public decimal Subtotal { get { return Qty * Price; } }
    }

    internal static class Store
    {
        public static void EnsureTables()
        {
            Execute(@"IF OBJECT_ID('orders','U') IS NULL
                CREATE TABLE orders(id INT IDENTITY(1,1) PRIMARY KEY, cashier NVARCHAR(200), total DECIMAL(12,2),
                    amount DECIMAL(12,2), change_amount DECIMAL(12,2), order_date DATETIME);
              IF OBJECT_ID('order_items','U') IS NULL
                CREATE TABLE order_items(id INT IDENTITY(1,1) PRIMARY KEY, order_id INT, prod_id NVARCHAR(200),
                    prod_name NVARCHAR(400), qty INT, price DECIMAL(12,2));
              IF OBJECT_ID('expenses','U') IS NULL
                CREATE TABLE expenses(id INT IDENTITY(1,1) PRIMARY KEY, note NVARCHAR(400), amount DECIMAL(12,2), spent_at DATETIME);
              IF COL_LENGTH('orders','cancelled') IS NULL
                ALTER TABLE orders ADD cancelled BIT NOT NULL DEFAULT 0;");
        }

        private static void Execute(string sql)
        {
            using (var c = new SqlConnection(AppPaths.ConnectionString))
            using (var cmd = new SqlCommand(sql, c)) { c.Open(); cmd.ExecuteNonQuery(); }
        }

        public static DataTable Query(string sql)
        {
            var table = new DataTable();
            using (var a = new SqlDataAdapter(sql, AppPaths.ConnectionString)) a.Fill(table);
            return table;
        }

        // Saves the order and reduces stock. Everything succeeds or nothing changes.
        public static int Pay(List<CartItem> items, decimal total, decimal amount)
        {
            EnsureTables();
            using (var c = new SqlConnection(AppPaths.ConnectionString))
            {
                c.Open();
                using (var t = c.BeginTransaction())
                {
                    var order = new SqlCommand("INSERT INTO orders(cashier,total,amount,change_amount,order_date,customer_id) OUTPUT INSERTED.id VALUES(@c,@t,@a,@ch,GETDATE(),@cu)", c, t);
                    order.Parameters.AddWithValue("@c", Session.Username);
                    order.Parameters.AddWithValue("@t", total);
                    order.Parameters.AddWithValue("@a", amount);
                    order.Parameters.AddWithValue("@ch", amount - total);
                    order.Parameters.AddWithValue("@cu", Session.CustomerId ?? DBNull.Value);
                    int orderId = (int)order.ExecuteScalar();
                    foreach (CartItem item in items)
                    {
                        var stock = new SqlCommand("UPDATE products SET prod_stock = prod_stock - @q WHERE prod_id = @p AND prod_stock >= @q AND prod_status = 'Available'", c, t);
                        stock.Parameters.AddWithValue("@q", item.Qty);
                        stock.Parameters.AddWithValue("@p", item.ProductId);
                        if (stock.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("Not enough stock, or product unavailable: " + item.Name);
                        var line = new SqlCommand("INSERT INTO order_items(order_id,prod_id,prod_name,qty,price) VALUES(@o,@p,@n,@q,@pr)", c, t);
                        line.Parameters.AddWithValue("@o", orderId);
                        line.Parameters.AddWithValue("@p", item.ProductId);
                        line.Parameters.AddWithValue("@n", item.Name);
                        line.Parameters.AddWithValue("@q", item.Qty);
                        line.Parameters.AddWithValue("@pr", item.Price);
                        line.ExecuteNonQuery();
                    }
                    t.Commit();   // an exception before this line rolls everything back
                    return orderId;
                }
            }
        }
    }
}
