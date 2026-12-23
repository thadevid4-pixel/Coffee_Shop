using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Cafe_Shop_Management_System
{
    internal static class Security
    {
        public static string Hash(string password)
        {
            if (password.StartsWith("PBKDF2$")) return password;   // unchanged stored hash (admin edit form)
            var salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            return "PBKDF2$" + Convert.ToBase64String(salt) + "$" + Derive(password, salt);
        }

        public static bool Verify(string password, string stored)
        {
            if (!stored.StartsWith("PBKDF2$")) return password == stored;   // old plain-text account
            var p = stored.Split('$');
            return Derive(password, Convert.FromBase64String(p[1])) == p[2];
        }

        private static string Derive(string password, byte[] salt)
        {
            using (var k = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
                return Convert.ToBase64String(k.GetBytes(32));
        }
    }

    internal static class Db
    {
        public static int Run(string sql, params object[] values)
        {
            using (var c = new SqlConnection(AppPaths.ConnectionString))
            using (var cmd = new SqlCommand(sql, c))
            {
                for (int i = 0; i < values.Length; i++) cmd.Parameters.AddWithValue("@p" + i, values[i]);
                c.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static DataTable Get(string sql, params object[] values)
        {
            var table = new DataTable();
            using (var a = new SqlDataAdapter(sql, AppPaths.ConnectionString))
            {
                for (int i = 0; i < values.Length; i++) a.SelectCommand.Parameters.AddWithValue("@p" + i, values[i]);
                a.Fill(table);
            }
            return table;
        }

        public static void WarnLowStock()
        {
            var names = Get("SELECT prod_name, prod_stock FROM products WHERE prod_stock <= 5").Rows.Cast<DataRow>()
                .Select(r => r[0] + " : " + r[1]).ToArray();
            if (names.Length > 0) MessageBox.Show(string.Join("\n", names), "Low stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void CancelOrder(int id)
        {
            // one batch in one transaction: mark cancelled once, then return the stock
            Run(@"SET XACT_ABORT ON; BEGIN TRAN;
                UPDATE orders SET cancelled = 1 WHERE id = @p0 AND cancelled = 0;
                IF @@ROWCOUNT = 1
                    UPDATE p SET prod_stock = p.prod_stock + i.q FROM products p
                    JOIN (SELECT prod_id, SUM(qty) q FROM order_items WHERE order_id = @p0 GROUP BY prod_id) i ON i.prod_id = p.prod_id;
                COMMIT;", id);
        }
    }
}
