using System.Drawing;
using System.Windows.Forms;

namespace Billing_Management.UI
{
    partial class frmEditTransaction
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
            txtReturn = new TextBox();
            lblReturn = new Label();
            btnEdit = new Button();
            txtQty = new TextBox();
            lblQty = new Label();
            txtRate = new TextBox();
            dgvTransactionDetails = new DataGridView();
            txtName = new TextBox();
            txtID = new TextBox();
            lblRate = new Label();
            lblName = new Label();
            lblProductID = new Label();
            dgvTransaction = new DataGridView();
            txtSearch = new TextBox();
            lblSearch = new Label();
            pnl_container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransactionDetails).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTransaction).BeginInit();
            SuspendLayout();
            // 
            // pnl_container
            // 
            pnl_container.Controls.Add(panel2);
            pnl_container.Controls.Add(txtReturn);
            pnl_container.Controls.Add(lblReturn);
            pnl_container.Controls.Add(btnEdit);
            pnl_container.Controls.Add(txtQty);
            pnl_container.Controls.Add(lblQty);
            pnl_container.Controls.Add(txtRate);
            pnl_container.Controls.Add(dgvTransactionDetails);
            pnl_container.Controls.Add(txtName);
            pnl_container.Controls.Add(txtID);
            pnl_container.Controls.Add(lblRate);
            pnl_container.Controls.Add(lblName);
            pnl_container.Controls.Add(lblProductID);
            pnl_container.Controls.Add(dgvTransaction);
            pnl_container.Controls.Add(txtSearch);
            pnl_container.Controls.Add(lblSearch);
            pnl_container.Dock = DockStyle.Fill;
            pnl_container.Location = new Point(0, 0);
            pnl_container.Name = "pnl_container";
            pnl_container.Size = new Size(808, 394);
            pnl_container.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkCyan;
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(808, 29);
            panel2.TabIndex = 83;
            // 
            // txtReturn
            // 
            txtReturn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtReturn.ForeColor = Color.Red;
            txtReturn.Location = new Point(110, 306);
            txtReturn.Name = "txtReturn";
            txtReturn.Size = new Size(215, 29);
            txtReturn.TabIndex = 66;
            // 
            // lblReturn
            // 
            lblReturn.AutoSize = true;
            lblReturn.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblReturn.Location = new Point(9, 312);
            lblReturn.Name = "lblReturn";
            lblReturn.Size = new Size(95, 17);
            lblReturn.TabIndex = 65;
            lblReturn.Text = "Return Amount";
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.DarkGoldenrod;
            btnEdit.FlatStyle = FlatStyle.Popup;
            btnEdit.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(169, 204);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 27);
            btnEdit.TabIndex = 64;
            btnEdit.Text = "EDIT";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // txtQty
            // 
            txtQty.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtQty.Location = new Point(88, 173);
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(238, 25);
            txtQty.TabIndex = 63;
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblQty.Location = new Point(10, 173);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(56, 17);
            lblQty.TabIndex = 62;
            lblQty.Text = "Quantity";
            // 
            // txtRate
            // 
            txtRate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtRate.Location = new Point(88, 132);
            txtRate.Name = "txtRate";
            txtRate.ReadOnly = true;
            txtRate.Size = new Size(238, 25);
            txtRate.TabIndex = 61;
            // 
            // dgvTransactionDetails
            // 
            dgvTransactionDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransactionDetails.Location = new Point(355, 173);
            dgvTransactionDetails.Name = "dgvTransactionDetails";
            dgvTransactionDetails.RowTemplate.Height = 25;
            dgvTransactionDetails.Size = new Size(439, 172);
            dgvTransactionDetails.TabIndex = 60;
            dgvTransactionDetails.RowHeaderMouseClick += dgvTransactionDetails_RowHeaderMouseClick_1;
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtName.Location = new Point(87, 90);
            txtName.Name = "txtName";
            txtName.ReadOnly = true;
            txtName.Size = new Size(238, 25);
            txtName.TabIndex = 59;
            // 
            // txtID
            // 
            txtID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtID.Location = new Point(87, 47);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(238, 25);
            txtID.TabIndex = 58;
            // 
            // lblRate
            // 
            lblRate.AutoSize = true;
            lblRate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblRate.Location = new Point(10, 135);
            lblRate.Name = "lblRate";
            lblRate.Size = new Size(36, 17);
            lblRate.TabIndex = 57;
            lblRate.Text = "Price";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblName.Location = new Point(9, 93);
            lblName.Name = "lblName";
            lblName.Size = new Size(43, 17);
            lblName.TabIndex = 56;
            lblName.Text = "Name";
            // 
            // lblProductID
            // 
            lblProductID.AutoSize = true;
            lblProductID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblProductID.Location = new Point(9, 50);
            lblProductID.Name = "lblProductID";
            lblProductID.Size = new Size(69, 17);
            lblProductID.TabIndex = 55;
            lblProductID.Text = "Product ID";
            // 
            // dgvTransaction
            // 
            dgvTransaction.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransaction.Location = new Point(355, 90);
            dgvTransaction.Name = "dgvTransaction";
            dgvTransaction.ReadOnly = true;
            dgvTransaction.RowTemplate.Height = 25;
            dgvTransaction.Size = new Size(439, 67);
            dgvTransaction.TabIndex = 54;
            dgvTransaction.RowHeaderMouseClick += dgvTransaction_RowHeaderMouseClick_1;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.Location = new Point(408, 47);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(386, 25);
            txtSearch.TabIndex = 53;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblSearch.Location = new Point(355, 50);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(47, 17);
            lblSearch.TabIndex = 52;
            lblSearch.Text = "Search";
            // 
            // frmEditTransaction
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(808, 394);
            Controls.Add(pnl_container);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmEditTransaction";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmEditTransaction";
            Load += frmEditTransaction_Load;
            pnl_container.ResumeLayout(false);
            pnl_container.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransactionDetails).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTransaction).EndInit();
            ResumeLayout(false);
        }

        #endregion

        public Panel pnl_container;
        private TextBox txtReturn;
        private Label lblReturn;
        private Button btnEdit;
        private TextBox txtQty;
        private Label lblQty;
        private TextBox txtRate;
        private DataGridView dgvTransactionDetails;
        private TextBox txtName;
        private TextBox txtID;
        private Label lblRate;
        private Label lblName;
        private Label lblProductID;
        private DataGridView dgvTransaction;
        private TextBox txtSearch;
        private Label lblSearch;
        private Panel panel2;
    }
}