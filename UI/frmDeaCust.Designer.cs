using System.Drawing;
using System.Windows.Forms;

namespace Billing_Management.UI
{
    partial class frmDeaCust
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
            pnl_container = new Panel();
            panel2 = new Panel();
            dgvDeaCust = new DataGridView();
            txtSearch = new TextBox();
            lblSearch = new Label();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnAdd = new Button();
            cmbDeaCust = new ComboBox();
            txtName = new TextBox();
            txtEmail = new TextBox();
            txtContact = new TextBox();
            txtAddress = new TextBox();
            txtDeaCustID = new TextBox();
            lblEmail = new Label();
            lblContact = new Label();
            lblType = new Label();
            lblName = new Label();
            lblAddress = new Label();
            lblID = new Label();
            pnl_container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeaCust).BeginInit();
            SuspendLayout();
            // 
            // pnl_container
            // 
            pnl_container.Controls.Add(panel2);
            pnl_container.Controls.Add(dgvDeaCust);
            pnl_container.Controls.Add(txtSearch);
            pnl_container.Controls.Add(lblSearch);
            pnl_container.Controls.Add(btnUpdate);
            pnl_container.Controls.Add(btnDelete);
            pnl_container.Controls.Add(btnAdd);
            pnl_container.Controls.Add(cmbDeaCust);
            pnl_container.Controls.Add(txtName);
            pnl_container.Controls.Add(txtEmail);
            pnl_container.Controls.Add(txtContact);
            pnl_container.Controls.Add(txtAddress);
            pnl_container.Controls.Add(txtDeaCustID);
            pnl_container.Controls.Add(lblEmail);
            pnl_container.Controls.Add(lblContact);
            pnl_container.Controls.Add(lblType);
            pnl_container.Controls.Add(lblName);
            pnl_container.Controls.Add(lblAddress);
            pnl_container.Controls.Add(lblID);
            pnl_container.Dock = DockStyle.Fill;
            pnl_container.Location = new Point(0, 0);
            pnl_container.Name = "pnl_container";
            pnl_container.Size = new Size(808, 473);
            pnl_container.TabIndex = 0;
            pnl_container.Paint += pnl_container_Paint;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkCyan;
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(808, 30);
            panel2.TabIndex = 82;
            // 
            // dgvDeaCust
            // 
            dgvDeaCust.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeaCust.Location = new Point(352, 89);
            dgvDeaCust.Name = "dgvDeaCust";
            dgvDeaCust.RowTemplate.Height = 25;
            dgvDeaCust.Size = new Size(421, 288);
            dgvDeaCust.TabIndex = 62;
            dgvDeaCust.RowHeaderMouseClick += dgvDeaCust_RowHeaderMouseClick_2;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.Location = new Point(405, 44);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(368, 25);
            txtSearch.TabIndex = 61;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblSearch.ForeColor = SystemColors.WindowText;
            lblSearch.Location = new Point(352, 47);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(47, 17);
            lblSearch.TabIndex = 60;
            lblSearch.Text = "Search";
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DarkGoldenrod;
            btnUpdate.FlatStyle = FlatStyle.Popup;
            btnUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(171, 394);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 27);
            btnUpdate.TabIndex = 59;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click_1;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.FlatStyle = FlatStyle.Popup;
            btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(252, 394);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 27);
            btnDelete.TabIndex = 58;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkGreen;
            btnAdd.FlatStyle = FlatStyle.Popup;
            btnAdd.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(90, 394);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 27);
            btnAdd.TabIndex = 57;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // cmbDeaCust
            // 
            cmbDeaCust.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            cmbDeaCust.FormattingEnabled = true;
            cmbDeaCust.Items.AddRange(new object[] { "Dealer", "Customer" });
            cmbDeaCust.Location = new Point(89, 89);
            cmbDeaCust.Name = "cmbDeaCust";
            cmbDeaCust.Size = new Size(238, 25);
            cmbDeaCust.TabIndex = 56;
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtName.Location = new Point(89, 130);
            txtName.Name = "txtName";
            txtName.Size = new Size(238, 25);
            txtName.TabIndex = 55;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtEmail.Location = new Point(89, 173);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(238, 25);
            txtEmail.TabIndex = 54;
            // 
            // txtContact
            // 
            txtContact.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtContact.Location = new Point(89, 216);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(238, 25);
            txtContact.TabIndex = 53;
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtAddress.Location = new Point(89, 259);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(238, 118);
            txtAddress.TabIndex = 52;
            // 
            // txtDeaCustID
            // 
            txtDeaCustID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtDeaCustID.Location = new Point(89, 44);
            txtDeaCustID.Name = "txtDeaCustID";
            txtDeaCustID.ReadOnly = true;
            txtDeaCustID.Size = new Size(238, 25);
            txtDeaCustID.TabIndex = 51;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblEmail.ForeColor = SystemColors.WindowText;
            lblEmail.Location = new Point(11, 176);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 17);
            lblEmail.TabIndex = 50;
            lblEmail.Text = "Email";
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblContact.ForeColor = SystemColors.WindowText;
            lblContact.Location = new Point(11, 219);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(52, 17);
            lblContact.TabIndex = 49;
            lblContact.Text = "Contact";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblType.ForeColor = SystemColors.WindowText;
            lblType.Location = new Point(11, 90);
            lblType.Name = "lblType";
            lblType.Size = new Size(35, 17);
            lblType.TabIndex = 48;
            lblType.Text = "Type";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblName.ForeColor = SystemColors.WindowText;
            lblName.Location = new Point(11, 133);
            lblName.Name = "lblName";
            lblName.Size = new Size(43, 17);
            lblName.TabIndex = 47;
            lblName.Text = "Name";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblAddress.ForeColor = SystemColors.WindowText;
            lblAddress.Location = new Point(11, 262);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(56, 17);
            lblAddress.TabIndex = 46;
            lblAddress.Text = "Address";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblID.ForeColor = SystemColors.WindowText;
            lblID.Location = new Point(11, 47);
            lblID.Name = "lblID";
            lblID.Size = new Size(72, 17);
            lblID.TabIndex = 45;
            lblID.Text = "DeaCust ID";
            // 
            // frmDeaCust
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(808, 473);
            Controls.Add(pnl_container);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmDeaCust";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmDeaCust";
            Load += frmDeaCust_Load;
            pnl_container.ResumeLayout(false);
            pnl_container.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeaCust).EndInit();
            ResumeLayout(false);
        }

        #endregion

        public Panel pnl_container;
        public DataGridView dgvDeaCust;
        private TextBox txtSearch;
        private Label lblSearch;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnAdd;
        private ComboBox cmbDeaCust;
        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtContact;
        private TextBox txtAddress;
        private TextBox txtDeaCustID;
        private Label lblEmail;
        private Label lblContact;
        private Label lblType;
        private Label lblName;
        private Label lblAddress;
        private Label lblID;
        private Panel panel2;
    }
}