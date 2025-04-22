using System.Drawing;
using System.Windows.Forms;

namespace Billing_Management.UI
{
    partial class frmProducts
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
            txtRate = new TextBox();
            lblRate = new Label();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnAdd = new Button();
            txtSearch = new TextBox();
            lblSearch = new Label();
            dgvProducts = new DataGridView();
            cmbCategory = new ComboBox();
            txtName = new TextBox();
            txtDescription = new TextBox();
            txtQty = new TextBox();
            txtID = new TextBox();
            lblQty = new Label();
            lblDescription = new Label();
            lblCategory = new Label();
            lblName = new Label();
            lblProductID = new Label();
            pnl_container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // pnl_container
            // 
            pnl_container.Controls.Add(panel2);
            pnl_container.Controls.Add(txtRate);
            pnl_container.Controls.Add(lblRate);
            pnl_container.Controls.Add(btnUpdate);
            pnl_container.Controls.Add(btnDelete);
            pnl_container.Controls.Add(btnAdd);
            pnl_container.Controls.Add(txtSearch);
            pnl_container.Controls.Add(lblSearch);
            pnl_container.Controls.Add(dgvProducts);
            pnl_container.Controls.Add(cmbCategory);
            pnl_container.Controls.Add(txtName);
            pnl_container.Controls.Add(txtDescription);
            pnl_container.Controls.Add(txtQty);
            pnl_container.Controls.Add(txtID);
            pnl_container.Controls.Add(lblQty);
            pnl_container.Controls.Add(lblDescription);
            pnl_container.Controls.Add(lblCategory);
            pnl_container.Controls.Add(lblName);
            pnl_container.Controls.Add(lblProductID);
            pnl_container.Dock = DockStyle.Fill;
            pnl_container.Location = new Point(0, 0);
            pnl_container.Name = "pnl_container";
            pnl_container.Size = new Size(808, 433);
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
            // txtRate
            // 
            txtRate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtRate.Location = new Point(91, 266);
            txtRate.Name = "txtRate";
            txtRate.Size = new Size(238, 25);
            txtRate.TabIndex = 57;
            // 
            // lblRate
            // 
            lblRate.AutoSize = true;
            lblRate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblRate.Location = new Point(11, 269);
            lblRate.Name = "lblRate";
            lblRate.Size = new Size(36, 17);
            lblRate.TabIndex = 56;
            lblRate.Text = "Price";
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DarkGoldenrod;
            btnUpdate.FlatStyle = FlatStyle.Popup;
            btnUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(173, 354);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 27);
            btnUpdate.TabIndex = 55;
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
            btnDelete.Location = new Point(254, 354);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 27);
            btnDelete.TabIndex = 54;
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
            btnAdd.Location = new Point(92, 354);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 27);
            btnAdd.TabIndex = 53;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.Location = new Point(405, 41);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(365, 25);
            txtSearch.TabIndex = 52;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblSearch.Location = new Point(352, 44);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(47, 17);
            lblSearch.TabIndex = 51;
            lblSearch.Text = "Search";
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(352, 84);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowTemplate.Height = 25;
            dgvProducts.Size = new Size(418, 250);
            dgvProducts.TabIndex = 50;
            dgvProducts.RowHeaderMouseClick += dgvProducts_RowHeaderMouseClick_1;
            // 
            // cmbCategory
            // 
            cmbCategory.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(91, 129);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(238, 25);
            cmbCategory.TabIndex = 49;
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtName.Location = new Point(91, 84);
            txtName.Name = "txtName";
            txtName.Size = new Size(238, 25);
            txtName.TabIndex = 48;
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtDescription.Location = new Point(91, 170);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(238, 83);
            txtDescription.TabIndex = 47;
            // 
            // txtQty
            // 
            txtQty.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtQty.Location = new Point(91, 309);
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(238, 25);
            txtQty.TabIndex = 46;
            // 
            // txtID
            // 
            txtID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtID.Location = new Point(91, 41);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(238, 25);
            txtID.TabIndex = 45;
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblQty.Location = new Point(11, 312);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(56, 17);
            lblQty.TabIndex = 44;
            lblQty.Text = "Quantity";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblDescription.Location = new Point(11, 173);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(74, 17);
            lblDescription.TabIndex = 43;
            lblDescription.Text = "Description";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblCategory.Location = new Point(11, 130);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(61, 17);
            lblCategory.TabIndex = 42;
            lblCategory.Text = "Category";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblName.Location = new Point(11, 87);
            lblName.Name = "lblName";
            lblName.Size = new Size(43, 17);
            lblName.TabIndex = 41;
            lblName.Text = "Name";
            // 
            // lblProductID
            // 
            lblProductID.AutoSize = true;
            lblProductID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblProductID.Location = new Point(11, 44);
            lblProductID.Name = "lblProductID";
            lblProductID.Size = new Size(69, 17);
            lblProductID.TabIndex = 40;
            lblProductID.Text = "Product ID";
            // 
            // frmProducts
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(808, 433);
            Controls.Add(pnl_container);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmProducts";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmProducts";
            Load += frmProducts_Load;
            pnl_container.ResumeLayout(false);
            pnl_container.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        public Panel pnl_container;
        private TextBox txtRate;
        private Label lblRate;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnAdd;
        private TextBox txtSearch;
        private Label lblSearch;
        public DataGridView dgvProducts;
        public ComboBox cmbCategory;
        private TextBox txtName;
        private TextBox txtDescription;
        private TextBox txtQty;
        private TextBox txtID;
        private Label lblQty;
        private Label lblDescription;
        private Label lblCategory;
        private Label lblName;
        private Label lblProductID;
        private Panel panel2;
    }
}