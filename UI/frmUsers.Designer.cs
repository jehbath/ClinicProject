using System.Drawing;
using System.Windows.Forms;

namespace Billing_Management.UI
{
    partial class frmUsers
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
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblContact = new Label();
            txtContact = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblGender = new Label();
            cmbGender = new ComboBox();
            lblUserType = new Label();
            cmbUserType = new ComboBox();
            lblUserID = new Label();
            txtUserID = new TextBox();
            dgvUsers = new DataGridView();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnAdd = new Button();
            lblDelete = new Button();
            lblUpdate = new Button();
            panel1 = new Panel();
            pnl_container = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            pnl_container.SuspendLayout();
            SuspendLayout();
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblFirstName.Location = new Point(12, 84);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(71, 17);
            lblFirstName.TabIndex = 54;
            lblFirstName.Text = "First Name";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtFirstName.Location = new Point(87, 84);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(166, 25);
            txtFirstName.TabIndex = 55;
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblContact.Location = new Point(10, 257);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(52, 17);
            lblContact.TabIndex = 56;
            lblContact.Text = "Contact";
            // 
            // txtContact
            // 
            txtContact.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtContact.Location = new Point(87, 254);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(166, 25);
            txtContact.TabIndex = 57;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblPassword.Location = new Point(10, 223);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(64, 17);
            lblPassword.TabIndex = 58;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtPassword.Location = new Point(87, 220);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(166, 25);
            txtPassword.TabIndex = 59;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblUsername.Location = new Point(10, 189);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(67, 17);
            lblUsername.TabIndex = 60;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtUsername.Location = new Point(87, 186);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(166, 25);
            txtUsername.TabIndex = 61;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblEmail.Location = new Point(10, 152);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 17);
            lblEmail.TabIndex = 62;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtEmail.Location = new Point(87, 149);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(166, 25);
            txtEmail.TabIndex = 63;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblLastName.Location = new Point(10, 121);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(70, 17);
            lblLastName.TabIndex = 64;
            lblLastName.Text = "Last Name";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtLastName.Location = new Point(87, 118);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(166, 25);
            txtLastName.TabIndex = 65;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblAddress.Location = new Point(10, 288);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(56, 17);
            lblAddress.TabIndex = 66;
            lblAddress.Text = "Address";
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtAddress.Location = new Point(87, 288);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(166, 81);
            txtAddress.TabIndex = 67;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblGender.Location = new Point(10, 386);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(51, 17);
            lblGender.TabIndex = 68;
            lblGender.Text = "Gender";
            // 
            // cmbGender
            // 
            cmbGender.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(87, 386);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(166, 25);
            cmbGender.TabIndex = 69;
            // 
            // lblUserType
            // 
            lblUserType.AutoSize = true;
            lblUserType.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblUserType.Location = new Point(10, 420);
            lblUserType.Name = "lblUserType";
            lblUserType.Size = new Size(66, 17);
            lblUserType.TabIndex = 70;
            lblUserType.Text = "User Type";
            // 
            // cmbUserType
            // 
            cmbUserType.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            cmbUserType.FormattingEnabled = true;
            cmbUserType.Items.AddRange(new object[] { "Admin", "User" });
            cmbUserType.Location = new Point(87, 420);
            cmbUserType.Name = "cmbUserType";
            cmbUserType.Size = new Size(166, 25);
            cmbUserType.TabIndex = 71;
            // 
            // lblUserID
            // 
            lblUserID.AutoSize = true;
            lblUserID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblUserID.Location = new Point(12, 54);
            lblUserID.Name = "lblUserID";
            lblUserID.Size = new Size(51, 17);
            lblUserID.TabIndex = 72;
            lblUserID.Text = "User ID";
            // 
            // txtUserID
            // 
            txtUserID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtUserID.Location = new Point(87, 51);
            txtUserID.Name = "txtUserID";
            txtUserID.ReadOnly = true;
            txtUserID.Size = new Size(166, 25);
            txtUserID.TabIndex = 73;
            // 
            // dgvUsers
            // 
            dgvUsers.BackgroundColor = Color.Snow;
            dgvUsers.BorderStyle = BorderStyle.Fixed3D;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(297, 84);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.RowTemplate.Height = 25;
            dgvUsers.Size = new Size(484, 327);
            dgvUsers.TabIndex = 74;
            dgvUsers.RowHeaderMouseClick += dgvUsers_RowHeaderMouseClick_1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblSearch.Location = new Point(299, 54);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(47, 17);
            lblSearch.TabIndex = 75;
            lblSearch.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.Location = new Point(374, 51);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(407, 25);
            txtSearch.TabIndex = 76;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkGreen;
            btnAdd.FlatStyle = FlatStyle.Popup;
            btnAdd.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(87, 454);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 27);
            btnAdd.TabIndex = 77;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click_2;
            // 
            // lblDelete
            // 
            lblDelete.BackColor = Color.Red;
            lblDelete.FlatStyle = FlatStyle.Popup;
            lblDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblDelete.ForeColor = Color.White;
            lblDelete.Location = new Point(249, 454);
            lblDelete.Name = "lblDelete";
            lblDelete.Size = new Size(75, 27);
            lblDelete.TabIndex = 78;
            lblDelete.Text = "DELETE";
            lblDelete.UseVisualStyleBackColor = false;
            lblDelete.Click += lblDelete_Click_2;
            // 
            // lblUpdate
            // 
            lblUpdate.BackColor = Color.DarkGoldenrod;
            lblUpdate.FlatStyle = FlatStyle.Popup;
            lblUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblUpdate.ForeColor = Color.White;
            lblUpdate.Location = new Point(168, 454);
            lblUpdate.Name = "lblUpdate";
            lblUpdate.Size = new Size(75, 27);
            lblUpdate.TabIndex = 79;
            lblUpdate.Text = "UPDATE";
            lblUpdate.UseVisualStyleBackColor = false;
            lblUpdate.Click += lblUpdate_Click_1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(808, 30);
            panel1.TabIndex = 80;
            // 
            // pnl_container
            // 
            pnl_container.BackColor = SystemColors.ScrollBar;
            pnl_container.Controls.Add(panel1);
            pnl_container.Controls.Add(lblUpdate);
            pnl_container.Controls.Add(lblDelete);
            pnl_container.Controls.Add(btnAdd);
            pnl_container.Controls.Add(txtSearch);
            pnl_container.Controls.Add(lblSearch);
            pnl_container.Controls.Add(dgvUsers);
            pnl_container.Controls.Add(txtUserID);
            pnl_container.Controls.Add(lblUserID);
            pnl_container.Controls.Add(cmbUserType);
            pnl_container.Controls.Add(lblUserType);
            pnl_container.Controls.Add(cmbGender);
            pnl_container.Controls.Add(lblGender);
            pnl_container.Controls.Add(txtAddress);
            pnl_container.Controls.Add(lblAddress);
            pnl_container.Controls.Add(txtLastName);
            pnl_container.Controls.Add(lblLastName);
            pnl_container.Controls.Add(txtEmail);
            pnl_container.Controls.Add(lblEmail);
            pnl_container.Controls.Add(txtUsername);
            pnl_container.Controls.Add(lblUsername);
            pnl_container.Controls.Add(txtPassword);
            pnl_container.Controls.Add(lblPassword);
            pnl_container.Controls.Add(txtContact);
            pnl_container.Controls.Add(lblContact);
            pnl_container.Controls.Add(txtFirstName);
            pnl_container.Controls.Add(lblFirstName);
            pnl_container.Dock = DockStyle.Fill;
            pnl_container.Location = new Point(0, 0);
            pnl_container.Name = "pnl_container";
            pnl_container.Size = new Size(808, 508);
            pnl_container.TabIndex = 0;
            pnl_container.Paint += pnl_container_Paint;
            // 
            // frmUsers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(808, 508);
            Controls.Add(pnl_container);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmUsers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Users";
            Load += frmUsers_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            pnl_container.ResumeLayout(false);
            pnl_container.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblContact;
        private TextBox txtContact;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblGender;
        private ComboBox cmbGender;
        private Label lblUserType;
        private ComboBox cmbUserType;
        private Label lblUserID;
        private TextBox txtUserID;
        public DataGridView dgvUsers;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button lblDelete;
        private Button lblUpdate;
        private Panel panel1;
        public Panel pnl_container;
    }
}