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
    public partial class CashierOrderForm : UserControl
    {
        private readonly List<CartItem> cart = new List<CartItem>();
        private List<AdminAddProductData> menu = new List<AdminAddProductData>();
        private const string ShopName = "COFFEE SHOP";
        private List<CartItem> paidItems;
        private int paidId;
        private decimal paidTotal, paidAmount;
        private DateTime paidDate;

        private readonly TextBox search = new TextBox { Width = 220 };
        private readonly NumericUpDown discount = new NumericUpDown { Maximum = 100, Width = 80 };
        private decimal paidDiscount;
        private readonly ComboBox customer = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };

        public CashierOrderForm()
        {
            InitializeComponent();
            CashierOrderForm_type.DropDownStyle = ComboBoxStyle.DropDownList;
            CashierOrderForm_productID.DropDownStyle = ComboBoxStyle.DropDownList;
            CashierOrderForm_qty.Minimum = 1;
            CashierOrderForm_qty.Maximum = 1000;
            CashierOrderForm_menu_table.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            CashierOrderForm_order_table.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            search.Location = new Point(CashierOrderForm_menu_table.Left + 90, CashierOrderForm_menu_table.Top - 28);
            CashierOrderForm_menu_table.Parent.Controls.Add(search);
            search.BringToFront();
            search.TextChanged += (s, e) => CashierOrderForm_menu_table.DataSource =
                menu.Where(p => p.productName.IndexOf(search.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            var amountBox = CashierOrderForm_amount;
            var price = CashierOrderForm_orderPrice;
            var table = CashierOrderForm_order_table;
            int discountTop = price.Top - 40, customerTop = discountTop - 40;
            table.Height = customerTop - 14 - table.Top;   // make room below the order list
            discount.Font = customer.Font = price.Font;
            discount.Width = customer.Width = amountBox.Width;
            discount.Location = new Point(amountBox.Left, discountTop);
            customer.Location = new Point(amountBox.Left, customerTop);
            customer.DisplayMember = "name";
            foreach (var pair in new[] { new { Text = "Customer :", Top = customerTop }, new { Text = "Discount (%) :", Top = discountTop } })
            {
                var caption = new Label { Text = pair.Text, Font = price.Font, ForeColor = Color.Black, TextAlign = ContentAlignment.MiddleRight,
                    Bounds = new Rectangle(amountBox.Left - 150, pair.Top, 140, 28) };
                amountBox.Parent.Controls.Add(caption);
                caption.BringToFront();
            }
            amountBox.Parent.Controls.Add(customer);
            amountBox.Parent.Controls.Add(discount);
            customer.BringToFront();
            discount.BringToFront();
            discount.ValueChanged += (s, e) => ShowCart();
            ShowProduct(null);
            ShowCart();

            CashierOrderForm_type.SelectedIndexChanged += (s, e) => FillIds();
            CashierOrderForm_productID.SelectedIndexChanged += (s, e) => ShowProduct(Selected());
            CashierOrderForm_menu_table.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var p = (AdminAddProductData)CashierOrderForm_menu_table.Rows[e.RowIndex].DataBoundItem;
                CashierOrderForm_type.SelectedItem = p.productType;
                CashierOrderForm_productID.SelectedItem = p.productId;
            };
            CashierOrderForm_amount.TextChanged += (s, e) => ShowChange();
            CashierOrder_btnRemove.Click += (s, e) => Remove();
            CashierOrder_btnClear.Click += (s, e) => { cart.Clear(); CashierOrderForm_amount.Clear(); ShowCart(); };
            CashierOrder_btnPay.Click += (s, e) => Pay();
            CashierOrder_btnReceipt.Click += (s, e) => PrintReceipt();

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                VisibleChanged += (s, e) => { if (Visible) displayAvialableProduct(); };
        }

        public void displayAvialableProduct()
        {
            var people = Db.Get("IF OBJECT_ID('customers','U') IS NOT NULL SELECT id, name FROM customers ORDER BY name");
            if (people.Columns.Count == 0) { people.Columns.Add("id", typeof(int)); people.Columns.Add("name"); }
            var walkIn = people.NewRow();
            walkIn["id"] = 0;
            walkIn["name"] = "Walk-in customer";
            people.Rows.InsertAt(walkIn, 0);
            customer.DataSource = people;
            search.Clear();
            menu = new AdminAddProductData().AvialableProductData();
            CashierOrderForm_menu_table.DataSource = menu;
            GridHelper.Setup(CashierOrderForm_menu_table,
                new[] { "productId=Product ID", "productName=Name", "productType=Type", "productStock=Stock", "productPrice=Price ($)" },
                new[] { "ID", "productStatus", "productImage", "DateInsert", "DateUpdate" });
            CashierOrderForm_type.Items.Clear();
            CashierOrderForm_type.Items.AddRange(menu.Select(p => p.productType).Distinct().ToArray());
            FillIds();
        }

        private void FillIds()
        {
            CashierOrderForm_productID.Items.Clear();
            CashierOrderForm_productID.Items.AddRange(menu
                .Where(p => p.productType == (string)CashierOrderForm_type.SelectedItem)
                .Select(p => p.productId).ToArray());
            ShowProduct(null);
        }

        private AdminAddProductData Selected()
        {
            return menu.FirstOrDefault(p => p.productId == (string)CashierOrderForm_productID.SelectedItem);
        }

        private void ShowProduct(AdminAddProductData p)
        {
            CashierOrderForm_productName.Text = p == null ? "-" : p.productName;
            CashierOrderForm_price.Text = p == null ? "0.00" : Convert.ToDecimal(p.productPrice).ToString("0.00");
            CashierOrderForm_qty.Value = 1;
        }

        private void CashierOrder_btnAdd_Click(object sender, EventArgs e)
        {
            var p = Selected();
            if (p == null) { Warn("Please choose a product first."); return; }
            var item = cart.FirstOrDefault(i => i.ProductId == p.productId);
            int qty = (int)CashierOrderForm_qty.Value;
            int already = item == null ? 0 : item.Qty;
            int stock;
            int.TryParse(p.productStock, out stock);
            if (already + qty > stock) { Warn("Only " + stock + " left in stock."); return; }
            if (item == null)
                cart.Add(new CartItem { ProductId = p.productId, Name = p.productName, Type = p.productType, Qty = qty, Price = Convert.ToDecimal(p.productPrice) });
            else item.Qty += qty;
            ShowCart();
        }

        private void Remove()
        {
            var row = CashierOrderForm_order_table.CurrentRow;
            if (row == null) { Warn("Select an item in the order first."); return; }
            cart.Remove((CartItem)row.DataBoundItem);
            ShowCart();
        }

        private decimal Total() { return Math.Round(cart.Sum(i => i.Subtotal) * (100 - discount.Value) / 100, 2); }

        private void ShowCart()
        {
            CashierOrderForm_order_table.DataSource = null;
            CashierOrderForm_order_table.DataSource = cart.ToList();
            GridHelper.Setup(CashierOrderForm_order_table, new[] { "Subtotal=Total" }, new[] { "ProductId", "Type" });
            CashierOrderForm_orderPrice.Text = Total().ToString("0.00");
            ShowChange();
        }

        private void ShowChange()
        {
            decimal amount;
            decimal.TryParse(CashierOrderForm_amount.Text, out amount);
            CashierOrderForm_change.Text = Math.Max(0, amount - Total()).ToString("0.00");
        }

        private void Pay()
        {
            decimal amount, total = Total();
            if (cart.Count == 0) { Warn("The order is empty."); return; }
            if (!decimal.TryParse(CashierOrderForm_amount.Text, out amount) || amount < total)
            { Warn("Enter an amount of at least $" + total.ToString("0.00")); return; }
            if (MessageBox.Show("Confirm payment?", "Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            CashierOrder_btnPay.Enabled = false;   // no double payment
            try
            {
                var picked = customer.SelectedItem as DataRowView;
                Session.CustomerId = picked == null || Convert.ToInt32(picked["id"]) == 0 ? null : picked["id"];
                int id = Store.Pay(cart, total, amount);
                paidId = id;
                paidItems = cart.ToList();
                paidTotal = total;
                paidDiscount = cart.Sum(i => i.Subtotal) - total;
                paidAmount = amount;
                paidDate = DateTime.Now;
                MessageBox.Show("Payment successful. Change: $" + (amount - total).ToString("0.00"));
                cart.Clear();
                CashierOrderForm_amount.Clear();
                discount.Value = 0;
                customer.SelectedIndex = 0;
                ShowCart();
                displayAvialableProduct();
                Db.WarnLowStock();
            }
            catch (Exception ex) { Warn("Payment failed: " + ex.Message); }
            finally { CashierOrder_btnPay.Enabled = true; }
        }

        private void PrintReceipt()
        {
            if (paidItems == null) { Warn("Pay an order first, then print its receipt."); return; }
            using (var doc = new PrintDocument())
            using (var preview = new PrintPreviewDialog())
            {
                // narrow receipt paper (units are 1/100 inch)
                doc.DefaultPageSettings.PaperSize = new PaperSize("Receipt", 320, 560 + paidItems.Count * 40);
                doc.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
                doc.PrintPage += (s, e) => DrawReceipt(e.Graphics);
                preview.Document = doc;
                preview.ClientSize = new Size(520, 700);
                preview.StartPosition = FormStartPosition.CenterScreen;
                preview.PrintPreviewControl.Zoom = 1.25;
                preview.ShowDialog();
            }
        }

        private void DrawReceipt(Graphics g)
        {
            const float left = 20, width = 280;
            float y = 15;
            using (var title = new Font("Consolas", 16, FontStyle.Bold))
            using (var bold = new Font("Consolas", 10, FontStyle.Bold))
            using (var normal = new Font("Consolas", 9))
            using (var solid = new Pen(Color.Gray, 1))
            using (var dashed = new Pen(Color.Gray, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            using (var center = new StringFormat { Alignment = StringAlignment.Center })
            using (var right = new StringFormat { Alignment = StringAlignment.Far })
            {
                Action<string, Font, float> middle = (text, font, height) =>
                {
                    g.DrawString(text, font, Brushes.Black, new RectangleF(left, y, width, height), center);
                    y += height;
                };
                Action<string, string, Font> row = (name, value, font) =>
                {
                    var box = new RectangleF(left, y, width, 18);
                    g.DrawString(name, font, Brushes.Black, box);
                    g.DrawString(value, font, Brushes.Black, box, right);
                    y += 18;
                };
                Action<Pen> line = pen => { g.DrawLine(pen, left, y + 6, left + width, y + 6); y += 14; };

                Image logo = Properties.Resources.coffee1;
                float logoWidth = 90f * logo.Width / logo.Height;
                g.DrawImage(logo, left + (width - logoWidth) / 2, y, logoWidth, 90);
                y += 95;
                middle(ShopName, title, 28);
                middle("Payment Receipt", normal, 18);
                line(solid);
                middle("\u2713 PAID", bold, 20);
                middle("$" + paidTotal.ToString("0.00"), title, 28);
                line(dashed);
                row("Receipt No:", "#" + paidId, normal);
                row("Date:", paidDate.ToString("dd/MM/yyyy"), normal);
                row("Time:", paidDate.ToString("hh:mm tt"), normal);
                row("Cashier:", Session.Username, normal);
                line(dashed);
                foreach (CartItem i in paidItems)
                {
                    g.DrawString(i.Name, bold, Brushes.Black, new RectangleF(left, y, width, 18));
                    y += 18;
                    row("  " + i.Qty + " x $" + i.Price.ToString("0.00"), "$" + i.Subtotal.ToString("0.00"), normal);
                }
                line(dashed);
                if (paidDiscount > 0) row("Discount", "-$" + paidDiscount.ToString("0.00"), normal);
                row("TOTAL", "$" + paidTotal.ToString("0.00"), bold);
                row("Cash", "$" + paidAmount.ToString("0.00"), normal);
                row("Change", "$" + (paidAmount - paidTotal).ToString("0.00"), normal);
                line(solid);
                middle("Thank you! Please come again.", normal, 18);
            }
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
