namespace Cafe_Shop_Management_System
{
    partial class Form1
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Form1_register = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.Form1_Username = new System.Windows.Forms.MaskedTextBox();
            this.Form1_Password = new System.Windows.Forms.MaskedTextBox();
            this.Form1_ShowPassword = new System.Windows.Forms.CheckBox();
            this.FormbtnLOGIN = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.Form1_register);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(334, 484);
            this.panel1.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(104, 387);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(128, 15);
            this.label7.TabIndex = 13;
            this.label7.Text = "Create an Account";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(12, 176);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(306, 22);
            this.label6.TabIndex = 12;
            this.label6.Text = "Coffee Shop Managemet System";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Cafe_Shop_Management_System.Properties.Resources.coffee1;
            this.pictureBox1.Location = new System.Drawing.Point(107, 51);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(106, 107);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // Form1_register
            // 
            this.Form1_register.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.Form1_register.FlatAppearance.BorderSize = 0;
            this.Form1_register.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Form1_register.ForeColor = System.Drawing.Color.White;
            this.Form1_register.Location = new System.Drawing.Point(12, 415);
            this.Form1_register.Name = "Form1_register";
            this.Form1_register.Size = new System.Drawing.Size(305, 41);
            this.Form1_register.TabIndex = 9;
            this.Form1_register.Text = "REGISTER";
            this.Form1_register.UseVisualStyleBackColor = false;
            this.Form1_register.Click += new System.EventHandler(this.Form1_register_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(662, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "X";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(462, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 22);
            this.label2.TabIndex = 2;
            this.label2.Text = "SIGN IN";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(368, 105);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "User name : ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(370, 182);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Password : ";
            // 
            // Form1_Username
            // 
            this.Form1_Username.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Form1_Username.Location = new System.Drawing.Point(371, 129);
            this.Form1_Username.Name = "Form1_Username";
            this.Form1_Username.Size = new System.Drawing.Size(269, 26);
            this.Form1_Username.TabIndex = 5;
            // 
            // Form1_Password
            // 
            this.Form1_Password.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Form1_Password.Location = new System.Drawing.Point(371, 205);
            this.Form1_Password.Name = "Form1_Password";
            this.Form1_Password.PasswordChar = '*';
            this.Form1_Password.Size = new System.Drawing.Size(269, 26);
            this.Form1_Password.TabIndex = 6;
            // 
            // Form1_ShowPassword
            // 
            this.Form1_ShowPassword.AutoSize = true;
            this.Form1_ShowPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Form1_ShowPassword.Location = new System.Drawing.Point(371, 251);
            this.Form1_ShowPassword.Name = "Form1_ShowPassword";
            this.Form1_ShowPassword.Size = new System.Drawing.Size(114, 19);
            this.Form1_ShowPassword.TabIndex = 7;
            this.Form1_ShowPassword.Text = "Show Password";
            this.Form1_ShowPassword.UseVisualStyleBackColor = true;
            this.Form1_ShowPassword.CheckedChanged += new System.EventHandler(this.Form1_ShowPassword_CheckedChanged);
            // 
            // FormbtnLOGIN
            // 
            this.FormbtnLOGIN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.FormbtnLOGIN.FlatAppearance.BorderSize = 0;
            this.FormbtnLOGIN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FormbtnLOGIN.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormbtnLOGIN.ForeColor = System.Drawing.Color.White;
            this.FormbtnLOGIN.Location = new System.Drawing.Point(549, 284);
            this.FormbtnLOGIN.Name = "FormbtnLOGIN";
            this.FormbtnLOGIN.Size = new System.Drawing.Size(91, 35);
            this.FormbtnLOGIN.TabIndex = 8;
            this.FormbtnLOGIN.Text = "LOGIN";
            this.FormbtnLOGIN.UseVisualStyleBackColor = false;
            this.FormbtnLOGIN.Click += new System.EventHandler(this.FormbtnLOGIN_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(685, 484);
            this.Controls.Add(this.FormbtnLOGIN);
            this.Controls.Add(this.Form1_ShowPassword);
            this.Controls.Add(this.Form1_Password);
            this.Controls.Add(this.Form1_Username);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MaskedTextBox Form1_Username;
        private System.Windows.Forms.MaskedTextBox Form1_Password;
        private System.Windows.Forms.CheckBox Form1_ShowPassword;
        private System.Windows.Forms.Button FormbtnLOGIN;
        private System.Windows.Forms.Button Form1_register;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
    }
}

