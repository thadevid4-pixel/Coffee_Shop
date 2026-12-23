namespace Cafe_Shop_Management_System
{
    partial class AdminAddProducts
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.AdminAddProducts_btnClear = new System.Windows.Forms.Button();
            this.AdminAddProducts_btnDelete = new System.Windows.Forms.Button();
            this.AdminAddProducts_btnUpdate = new System.Windows.Forms.Button();
            this.AdminAddProducts_btnAdd = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.AdminAddProducts_image = new System.Windows.Forms.PictureBox();
            this.AdminAddProducts_import = new System.Windows.Forms.Button();
            this.AdminAddProducts_status = new System.Windows.Forms.ComboBox();
            this.AdminAddProducts_type = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.AdminAddProducts_price = new System.Windows.Forms.MaskedTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.AdminAddProducts_stock = new System.Windows.Forms.MaskedTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.AdminAddProducts_name = new System.Windows.Forms.MaskedTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.AdminAddProducts_id = new System.Windows.Forms.MaskedTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AdminAddProducts_image)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Location = new System.Drawing.Point(21, 14);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1066, 374);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(10, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 22);
            this.label1.TabIndex = 3;
            this.label1.Text = "Data of Products";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new System.Drawing.Point(12, 37);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(1032, 315);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.AdminAddProducts_btnClear);
            this.panel2.Controls.Add(this.AdminAddProducts_btnDelete);
            this.panel2.Controls.Add(this.AdminAddProducts_btnUpdate);
            this.panel2.Controls.Add(this.AdminAddProducts_btnAdd);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.AdminAddProducts_import);
            this.panel2.Controls.Add(this.AdminAddProducts_status);
            this.panel2.Controls.Add(this.AdminAddProducts_type);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.AdminAddProducts_price);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.AdminAddProducts_stock);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.AdminAddProducts_name);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.AdminAddProducts_id);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(21, 426);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1066, 314);
            this.panel2.TabIndex = 1;
            // 
            // AdminAddProducts_btnClear
            // 
            this.AdminAddProducts_btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.AdminAddProducts_btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminAddProducts_btnClear.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProducts_btnClear.ForeColor = System.Drawing.Color.White;
            this.AdminAddProducts_btnClear.Location = new System.Drawing.Point(514, 199);
            this.AdminAddProducts_btnClear.Name = "AdminAddProducts_btnClear";
            this.AdminAddProducts_btnClear.Size = new System.Drawing.Size(116, 44);
            this.AdminAddProducts_btnClear.TabIndex = 23;
            this.AdminAddProducts_btnClear.Text = "CLEAR";
            this.AdminAddProducts_btnClear.UseVisualStyleBackColor = false;
            this.AdminAddProducts_btnClear.Click += new System.EventHandler(this.AdminAddProducts_btnClear_Click);
            // 
            // AdminAddProducts_btnDelete
            // 
            this.AdminAddProducts_btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.AdminAddProducts_btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminAddProducts_btnDelete.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProducts_btnDelete.ForeColor = System.Drawing.Color.White;
            this.AdminAddProducts_btnDelete.Location = new System.Drawing.Point(350, 199);
            this.AdminAddProducts_btnDelete.Name = "AdminAddProducts_btnDelete";
            this.AdminAddProducts_btnDelete.Size = new System.Drawing.Size(123, 44);
            this.AdminAddProducts_btnDelete.TabIndex = 22;
            this.AdminAddProducts_btnDelete.Text = "DELETE";
            this.AdminAddProducts_btnDelete.UseVisualStyleBackColor = false;
            this.AdminAddProducts_btnDelete.Click += new System.EventHandler(this.AdminAddProducts_btnDelete_Click);
            // 
            // AdminAddProducts_btnUpdate
            // 
            this.AdminAddProducts_btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.AdminAddProducts_btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminAddProducts_btnUpdate.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProducts_btnUpdate.ForeColor = System.Drawing.Color.White;
            this.AdminAddProducts_btnUpdate.Location = new System.Drawing.Point(183, 199);
            this.AdminAddProducts_btnUpdate.Name = "AdminAddProducts_btnUpdate";
            this.AdminAddProducts_btnUpdate.Size = new System.Drawing.Size(116, 44);
            this.AdminAddProducts_btnUpdate.TabIndex = 21;
            this.AdminAddProducts_btnUpdate.Text = "UPDATE";
            this.AdminAddProducts_btnUpdate.UseVisualStyleBackColor = false;
            this.AdminAddProducts_btnUpdate.Click += new System.EventHandler(this.AdminAddProducts_btnUpdate_Click);
            // 
            // AdminAddProducts_btnAdd
            // 
            this.AdminAddProducts_btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.AdminAddProducts_btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminAddProducts_btnAdd.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProducts_btnAdd.ForeColor = System.Drawing.Color.White;
            this.AdminAddProducts_btnAdd.Location = new System.Drawing.Point(22, 199);
            this.AdminAddProducts_btnAdd.Name = "AdminAddProducts_btnAdd";
            this.AdminAddProducts_btnAdd.Size = new System.Drawing.Size(123, 44);
            this.AdminAddProducts_btnAdd.TabIndex = 20;
            this.AdminAddProducts_btnAdd.Text = "ADD";
            this.AdminAddProducts_btnAdd.UseVisualStyleBackColor = false;
            this.AdminAddProducts_btnAdd.Click += new System.EventHandler(this.AdminAddProducts_btnAdd_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.DarkGray;
            this.panel3.Controls.Add(this.AdminAddProducts_image);
            this.panel3.Location = new System.Drawing.Point(903, 20);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(141, 133);
            this.panel3.TabIndex = 19;
            // 
            // AdminAddProducts_image
            // 
            this.AdminAddProducts_image.Location = new System.Drawing.Point(0, 0);
            this.AdminAddProducts_image.Name = "AdminAddProducts_image";
            this.AdminAddProducts_image.Size = new System.Drawing.Size(141, 133);
            this.AdminAddProducts_image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.AdminAddProducts_image.TabIndex = 17;
            this.AdminAddProducts_image.TabStop = false;
            // 
            // AdminAddProducts_import
            // 
            this.AdminAddProducts_import.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.AdminAddProducts_import.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminAddProducts_import.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.AdminAddProducts_import.ForeColor = System.Drawing.Color.White;
            this.AdminAddProducts_import.Location = new System.Drawing.Point(903, 170);
            this.AdminAddProducts_import.Name = "AdminAddProducts_import";
            this.AdminAddProducts_import.Size = new System.Drawing.Size(141, 41);
            this.AdminAddProducts_import.TabIndex = 18;
            this.AdminAddProducts_import.Text = "Import";
            this.AdminAddProducts_import.UseVisualStyleBackColor = false;
            this.AdminAddProducts_import.Click += new System.EventHandler(this.AdminAddProducts_import_Click);
            // 
            // AdminAddProducts_status
            // 
            this.AdminAddProducts_status.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProducts_status.FormattingEnabled = true;
            this.AdminAddProducts_status.Items.AddRange(new object[] {
            "Available",
            "Unavailable"});
            this.AdminAddProducts_status.Location = new System.Drawing.Point(432, 114);
            this.AdminAddProducts_status.Name = "AdminAddProducts_status";
            this.AdminAddProducts_status.Size = new System.Drawing.Size(198, 26);
            this.AdminAddProducts_status.TabIndex = 16;
            // 
            // AdminAddProducts_type
            // 
            this.AdminAddProducts_type.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProducts_type.FormattingEnabled = true;
            this.AdminAddProducts_type.Items.AddRange(new object[] {
            "Meal ",
            "Drinks"});
            this.AdminAddProducts_type.Location = new System.Drawing.Point(126, 105);
            this.AdminAddProducts_type.Name = "AdminAddProducts_type";
            this.AdminAddProducts_type.Size = new System.Drawing.Size(185, 26);
            this.AdminAddProducts_type.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(347, 114);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 17);
            this.label7.TabIndex = 13;
            this.label7.Text = "Status: ";
            // 
            // AdminAddProducts_price
            // 
            this.AdminAddProducts_price.BackColor = System.Drawing.Color.White;
            this.AdminAddProducts_price.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProducts_price.Location = new System.Drawing.Point(432, 70);
            this.AdminAddProducts_price.Name = "AdminAddProducts_price";
            this.AdminAddProducts_price.Size = new System.Drawing.Size(198, 26);
            this.AdminAddProducts_price.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(330, 74);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 17);
            this.label6.TabIndex = 11;
            this.label6.Text = "Price ($) : ";
            // 
            // AdminAddProducts_stock
            // 
            this.AdminAddProducts_stock.BackColor = System.Drawing.Color.White;
            this.AdminAddProducts_stock.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProducts_stock.Location = new System.Drawing.Point(432, 20);
            this.AdminAddProducts_stock.Name = "AdminAddProducts_stock";
            this.AdminAddProducts_stock.Size = new System.Drawing.Size(198, 26);
            this.AdminAddProducts_stock.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(347, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 17);
            this.label5.TabIndex = 9;
            this.label5.Text = "Stock : ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(64, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 17);
            this.label4.TabIndex = 7;
            this.label4.Text = "Type : ";
            // 
            // AdminAddProducts_name
            // 
            this.AdminAddProducts_name.BackColor = System.Drawing.Color.White;
            this.AdminAddProducts_name.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProducts_name.Location = new System.Drawing.Point(126, 66);
            this.AdminAddProducts_name.Name = "AdminAddProducts_name";
            this.AdminAddProducts_name.Size = new System.Drawing.Size(185, 26);
            this.AdminAddProducts_name.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(11, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 17);
            this.label3.TabIndex = 5;
            this.label3.Text = "Product Name: ";
            // 
            // AdminAddProducts_id
            // 
            this.AdminAddProducts_id.BackColor = System.Drawing.Color.White;
            this.AdminAddProducts_id.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminAddProducts_id.Location = new System.Drawing.Point(126, 20);
            this.AdminAddProducts_id.Name = "AdminAddProducts_id";
            this.AdminAddProducts_id.Size = new System.Drawing.Size(185, 26);
            this.AdminAddProducts_id.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(19, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Product ID: ";
            // 
            // AdminAddProducts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "AdminAddProducts";
            this.Size = new System.Drawing.Size(1087, 713);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.AdminAddProducts_image)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.MaskedTextBox AdminAddProducts_price;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.MaskedTextBox AdminAddProducts_stock;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MaskedTextBox AdminAddProducts_name;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MaskedTextBox AdminAddProducts_id;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox AdminAddProducts_status;
        private System.Windows.Forms.ComboBox AdminAddProducts_type;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button AdminAddProducts_import;
        private System.Windows.Forms.PictureBox AdminAddProducts_image;
        private System.Windows.Forms.Button AdminAddProducts_btnClear;
        private System.Windows.Forms.Button AdminAddProducts_btnDelete;
        private System.Windows.Forms.Button AdminAddProducts_btnUpdate;
        private System.Windows.Forms.Button AdminAddProducts_btnAdd;
    }
}
