using System.Drawing;
using System.Windows.Forms;

namespace Billing_Management.UI
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            panel1 = new Panel();
            lblButton = new Button();
            cmbUserType = new ComboBox();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            lblUserType = new Label();
            lblPassword = new Label();
            lblUsername = new Label();
            lblHeader = new Label();
            pbClose = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbClose).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblButton);
            panel1.Controls.Add(cmbUserType);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(lblUserType);
            panel1.Controls.Add(lblPassword);
            panel1.Controls.Add(lblUsername);
            panel1.Controls.Add(lblHeader);
            panel1.Location = new Point(12, 47);
            panel1.Name = "panel1";
            panel1.Size = new Size(381, 398);
            panel1.TabIndex = 0;
            // 
            // lblButton
            // 
            lblButton.BackColor = Color.DarkSlateGray;
            lblButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblButton.ForeColor = Color.White;
            lblButton.Location = new Point(128, 281);
            lblButton.Name = "lblButton";
            lblButton.Size = new Size(122, 47);
            lblButton.TabIndex = 7;
            lblButton.Text = "Login";
            lblButton.UseVisualStyleBackColor = false;
            lblButton.Click += lblButton_Click;
            // 
            // cmbUserType
            // 
            cmbUserType.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            cmbUserType.FormattingEnabled = true;
            cmbUserType.Items.AddRange(new object[] { "Admin", "User" });
            cmbUserType.Location = new Point(47, 234);
            cmbUserType.Name = "cmbUserType";
            cmbUserType.Size = new Size(275, 25);
            cmbUserType.TabIndex = 6;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtPassword.Location = new Point(47, 169);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(275, 25);
            txtPassword.TabIndex = 5;
            txtPassword.TextChanged += textBox1_TextChanged;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtUsername.Location = new Point(47, 111);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(275, 25);
            txtUsername.TabIndex = 4;
            // 
            // lblUserType
            // 
            lblUserType.AutoSize = true;
            lblUserType.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblUserType.Location = new Point(47, 218);
            lblUserType.Name = "lblUserType";
            lblUserType.Size = new Size(56, 13);
            lblUserType.TabIndex = 3;
            lblUserType.Text = "User Type";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblPassword.Location = new Point(47, 153);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(56, 13);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblUsername.Location = new Point(47, 95);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(58, 13);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblHeader.Location = new Point(151, 22);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(71, 25);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "LOGIN";
            // 
            // pbClose
            // 
            pbClose.Image = (Image)resources.GetObject("pbClose.Image");
            pbClose.Location = new Point(356, -1);
            pbClose.Name = "pbClose";
            pbClose.Size = new Size(78, 42);
            pbClose.SizeMode = PictureBoxSizeMode.StretchImage;
            pbClose.TabIndex = 8;
            pbClose.TabStop = false;
            pbClose.Click += pictureBoxClose_Click_1;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkCyan;
            ClientSize = new Size(416, 478);
            Controls.Add(pbClose);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmL";
            Load += frmLogin_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbClose).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblUserType;
        private Label lblPassword;
        private Label lblUsername;
        private Label lblHeader;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Button lblButton;
        private ComboBox cmbUserType;
        private PictureBox pbClose;
    }
}