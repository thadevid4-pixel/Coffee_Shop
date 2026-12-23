namespace Cafe_Shop_Management_System
{
    partial class CashierOrderForm
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.CashierOrderForm_menu_table = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.CashierOrder_btnClear = new System.Windows.Forms.Button();
            this.CashierOrder_btnRemove = new System.Windows.Forms.Button();
            this.CashierOrder_btnAdd = new System.Windows.Forms.Button();
            this.CashierOrderForm_price = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.CashierOrderForm_qty = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.CashierOrderForm_productName = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.CashierOrderForm_productID = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.CashierOrderForm_type = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.CashierOrder_btnReceipt = new System.Windows.Forms.Button();
            this.CashierOrder_btnPay = new System.Windows.Forms.Button();
            this.CashierOrderForm_change = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.CashierOrderForm_amount = new System.Windows.Forms.MaskedTextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.CashierOrderForm_orderPrice = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.CashierOrderForm_order_table = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CashierOrderForm_menu_table)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CashierOrderForm_qty)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CashierOrderForm_order_table)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.CashierOrderForm_menu_table);
            this.panel1.Location = new System.Drawing.Point(16, 21);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(710, 325);
            this.panel1.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(23, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 17);
            this.label1.TabIndex = 3;
            this.label1.Text = "Menu";
            // 
            // CashierOrderForm_menu_table
            // 
            this.CashierOrderForm_menu_table.AllowUserToAddRows = false;
            this.CashierOrderForm_menu_table.AllowUserToDeleteRows = false;
            this.CashierOrderForm_menu_table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.CashierOrderForm_menu_table.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.CashierOrderForm_menu_table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.CashierOrderForm_menu_table.DefaultCellStyle = dataGridViewCellStyle2;
            this.CashierOrderForm_menu_table.EnableHeadersVisualStyles = false;
            this.CashierOrderForm_menu_table.Location = new System.Drawing.Point(19, 43);
            this.CashierOrderForm_menu_table.Name = "CashierOrderForm_menu_table";
            this.CashierOrderForm_menu_table.ReadOnly = true;
            this.CashierOrderForm_menu_table.RowHeadersVisible = false;
            this.CashierOrderForm_menu_table.Size = new System.Drawing.Size(670, 260);
            this.CashierOrderForm_menu_table.TabIndex = 2;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.CashierOrder_btnClear);
            this.panel2.Controls.Add(this.CashierOrder_btnRemove);
            this.panel2.Controls.Add(this.CashierOrder_btnAdd);
            this.panel2.Controls.Add(this.CashierOrderForm_price);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.CashierOrderForm_qty);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.CashierOrderForm_productName);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.CashierOrderForm_productID);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.CashierOrderForm_type);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(16, 390);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(710, 325);
            this.panel2.TabIndex = 4;
            // 
            // CashierOrder_btnClear
            // 
            this.CashierOrder_btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.CashierOrder_btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CashierOrder_btnClear.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashierOrder_btnClear.ForeColor = System.Drawing.Color.White;
            this.CashierOrder_btnClear.Location = new System.Drawing.Point(504, 244);
            this.CashierOrder_btnClear.Name = "CashierOrder_btnClear";
            this.CashierOrder_btnClear.Size = new System.Drawing.Size(171, 44);
            this.CashierOrder_btnClear.TabIndex = 23;
            this.CashierOrder_btnClear.Text = "CLEAR";
            this.CashierOrder_btnClear.UseVisualStyleBackColor = false;
            // 
            // CashierOrder_btnRemove
            // 
            this.CashierOrder_btnRemove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.CashierOrder_btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CashierOrder_btnRemove.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashierOrder_btnRemove.ForeColor = System.Drawing.Color.White;
            this.CashierOrder_btnRemove.Location = new System.Drawing.Point(271, 244);
            this.CashierOrder_btnRemove.Name = "CashierOrder_btnRemove";
            this.CashierOrder_btnRemove.Size = new System.Drawing.Size(171, 44);
            this.CashierOrder_btnRemove.TabIndex = 22;
            this.CashierOrder_btnRemove.Text = "REMOVE";
            this.CashierOrder_btnRemove.UseVisualStyleBackColor = false;
            // 
            // CashierOrder_btnAdd
            // 
            this.CashierOrder_btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.CashierOrder_btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CashierOrder_btnAdd.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashierOrder_btnAdd.ForeColor = System.Drawing.Color.White;
            this.CashierOrder_btnAdd.Location = new System.Drawing.Point(40, 244);
            this.CashierOrder_btnAdd.Name = "CashierOrder_btnAdd";
            this.CashierOrder_btnAdd.Size = new System.Drawing.Size(171, 44);
            this.CashierOrder_btnAdd.TabIndex = 21;
            this.CashierOrder_btnAdd.Text = "ADD";
            this.CashierOrder_btnAdd.UseVisualStyleBackColor = false;
            this.CashierOrder_btnAdd.Click += new System.EventHandler(this.CashierOrder_btnAdd_Click);
            // 
            // CashierOrderForm_price
            // 
            this.CashierOrderForm_price.AutoSize = true;
            this.CashierOrderForm_price.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashierOrderForm_price.Location = new System.Drawing.Point(142, 153);
            this.CashierOrderForm_price.Name = "CashierOrderForm_price";
            this.CashierOrderForm_price.Size = new System.Drawing.Size(35, 17);
            this.CashierOrderForm_price.TabIndex = 20;
            this.CashierOrderForm_price.Text = "100";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(53, 153);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(83, 17);
            this.label8.TabIndex = 19;
            this.label8.Text = "Price ($) : ";
            // 
            // CashierOrderForm_qty
            // 
            this.CashierOrderForm_qty.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashierOrderForm_qty.Location = new System.Drawing.Point(477, 93);
            this.CashierOrderForm_qty.Name = "CashierOrderForm_qty";
            this.CashierOrderForm_qty.Size = new System.Drawing.Size(198, 26);
            this.CashierOrderForm_qty.TabIndex = 18;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(390, 98);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 17);
            this.label6.TabIndex = 17;
            this.label6.Text = "Quantity : ";
            // 
            // CashierOrderForm_productName
            // 
            this.CashierOrderForm_productName.AutoSize = true;
            this.CashierOrderForm_productName.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashierOrderForm_productName.Location = new System.Drawing.Point(142, 100);
            this.CashierOrderForm_productName.Name = "CashierOrderForm_productName";
            this.CashierOrderForm_productName.Size = new System.Drawing.Size(101, 17);
            this.CashierOrderForm_productName.TabIndex = 16;
            this.CashierOrderForm_productName.Text = "Test Product";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(11, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(125, 17);
            this.label3.TabIndex = 15;
            this.label3.Text = "Product Name : ";
            // 
            // CashierOrderForm_productID
            // 
            this.CashierOrderForm_productID.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashierOrderForm_productID.FormattingEnabled = true;
            this.CashierOrderForm_productID.Items.AddRange(new object[] {
            "Active",
            "Inactive",
            "Approval"});
            this.CashierOrderForm_productID.Location = new System.Drawing.Point(478, 42);
            this.CashierOrderForm_productID.Name = "CashierOrderForm_productID";
            this.CashierOrderForm_productID.Size = new System.Drawing.Size(198, 26);
            this.CashierOrderForm_productID.TabIndex = 14;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(373, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 17);
            this.label2.TabIndex = 13;
            this.label2.Text = "Product ID : ";
            // 
            // CashierOrderForm_type
            // 
            this.CashierOrderForm_type.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashierOrderForm_type.FormattingEnabled = true;
            this.CashierOrderForm_type.Items.AddRange(new object[] {
            "Active",
            "Inactive",
            "Approval"});
            this.CashierOrderForm_type.Location = new System.Drawing.Point(139, 40);
            this.CashierOrderForm_type.Name = "CashierOrderForm_type";
            this.CashierOrderForm_type.Size = new System.Drawing.Size(198, 26);
            this.CashierOrderForm_type.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(80, 44);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 17);
            this.label5.TabIndex = 11;
            this.label5.Text = "Type : ";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.CashierOrder_btnReceipt);
            this.panel3.Controls.Add(this.CashierOrder_btnPay);
            this.panel3.Controls.Add(this.CashierOrderForm_change);
            this.panel3.Controls.Add(this.label13);
            this.panel3.Controls.Add(this.CashierOrderForm_amount);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.CashierOrderForm_orderPrice);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.CashierOrderForm_order_table);
            this.panel3.Location = new System.Drawing.Point(752, 21);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(343, 694);
            this.panel3.TabIndex = 4;
            // 
            // CashierOrder_btnReceipt
            // 
            this.CashierOrder_btnReceipt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.CashierOrder_btnReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CashierOrder_btnReceipt.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashierOrder_btnReceipt.ForeColor = System.Drawing.Color.White;
            this.CashierOrder_btnReceipt.Location = new System.Drawing.Point(26, 613);
            this.CashierOrder_btnReceipt.Name = "CashierOrder_btnReceipt";
            this.CashierOrder_btnReceipt.Size = new System.Drawing.Size(296, 44);
            this.CashierOrder_btnReceipt.TabIndex = 27;
            this.CashierOrder_btnReceipt.Text = "RECEIPT";
            this.CashierOrder_btnReceipt.UseVisualStyleBackColor = false;
            // 
            // CashierOrder_btnPay
            // 
            this.CashierOrder_btnPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.CashierOrder_btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CashierOrder_btnPay.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashierOrder_btnPay.ForeColor = System.Drawing.Color.White;
            this.CashierOrder_btnPay.Location = new System.Drawing.Point(26, 553);
            this.CashierOrder_btnPay.Name = "CashierOrder_btnPay";
            this.CashierOrder_btnPay.Size = new System.Drawing.Size(296, 44);
            this.CashierOrder_btnPay.TabIndex = 24;
            this.CashierOrder_btnPay.Text = "PAY";
            this.CashierOrder_btnPay.UseVisualStyleBackColor = false;
            // 
            // CashierOrderForm_change
            // 
            this.CashierOrderForm_change.AutoSize = true;
            this.CashierOrderForm_change.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashierOrderForm_change.Location = new System.Drawing.Point(174, 500);
            this.CashierOrderForm_change.Name = "CashierOrderForm_change";
            this.CashierOrderForm_change.Size = new System.Drawing.Size(17, 17);
            this.CashierOrderForm_change.TabIndex = 26;
            this.CashierOrderForm_change.Text = "0";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(70, 500);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(100, 17);
            this.label13.TabIndex = 25;
            this.label13.Text = "Change ($) : ";
            // 
            // CashierOrderForm_amount
            // 
            this.CashierOrderForm_amount.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashierOrderForm_amount.Location = new System.Drawing.Point(173, 450);
            this.CashierOrderForm_amount.Name = "CashierOrderForm_amount";
            this.CashierOrderForm_amount.Size = new System.Drawing.Size(144, 26);
            this.CashierOrderForm_amount.TabIndex = 24;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(76, 459);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(92, 17);
            this.label11.TabIndex = 23;
            this.label11.Text = "Amount ($):";
            // 
            // CashierOrderForm_orderPrice
            // 
            this.CashierOrderForm_orderPrice.AutoSize = true;
            this.CashierOrderForm_orderPrice.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CashierOrderForm_orderPrice.Location = new System.Drawing.Point(174, 413);
            this.CashierOrderForm_orderPrice.Name = "CashierOrderForm_orderPrice";
            this.CashierOrderForm_orderPrice.Size = new System.Drawing.Size(35, 17);
            this.CashierOrderForm_orderPrice.TabIndex = 22;
            this.CashierOrderForm_orderPrice.Text = "100";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(86, 413);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(83, 17);
            this.label10.TabIndex = 21;
            this.label10.Text = "Price ($) : ";
            // 
            // CashierOrderForm_order_table
            // 
            this.CashierOrderForm_order_table.AllowUserToAddRows = false;
            this.CashierOrderForm_order_table.AllowUserToDeleteRows = false;
            this.CashierOrderForm_order_table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.CashierOrderForm_order_table.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.CashierOrderForm_order_table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.CashierOrderForm_order_table.DefaultCellStyle = dataGridViewCellStyle4;
            this.CashierOrderForm_order_table.EnableHeadersVisualStyles = false;
            this.CashierOrderForm_order_table.Location = new System.Drawing.Point(26, 43);
            this.CashierOrderForm_order_table.Name = "CashierOrderForm_order_table";
            this.CashierOrderForm_order_table.ReadOnly = true;
            this.CashierOrderForm_order_table.RowHeadersVisible = false;
            this.CashierOrderForm_order_table.Size = new System.Drawing.Size(293, 325);
            this.CashierOrderForm_order_table.TabIndex = 2;
            // 
            // CashierOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "CashierOrderForm";
            this.Size = new System.Drawing.Size(1108, 743);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CashierOrderForm_menu_table)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CashierOrderForm_qty)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CashierOrderForm_order_table)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox CashierOrderForm_productID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox CashierOrderForm_type;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label CashierOrderForm_productName;
        private System.Windows.Forms.Label CashierOrderForm_price;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown CashierOrderForm_qty;
        private System.Windows.Forms.Button CashierOrder_btnClear;
        private System.Windows.Forms.Button CashierOrder_btnRemove;
        private System.Windows.Forms.Button CashierOrder_btnAdd;
        private System.Windows.Forms.DataGridView CashierOrderForm_menu_table;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label CashierOrderForm_orderPrice;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView CashierOrderForm_order_table;
        private System.Windows.Forms.MaskedTextBox CashierOrderForm_amount;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button CashierOrder_btnPay;
        private System.Windows.Forms.Label CashierOrderForm_change;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button CashierOrder_btnReceipt;
    }
}
