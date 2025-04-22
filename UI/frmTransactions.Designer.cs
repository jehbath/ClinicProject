using System.Drawing;
using System.Windows.Forms;

namespace Billing_Management.UI
{
    partial class frmTransactions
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
            txtSearch = new TextBox();
            lblSearch = new Label();
            cmbTransactionType = new ComboBox();
            dgvTransactions = new DataGridView();
            pnl_container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
            SuspendLayout();
            // 
            // pnl_container
            // 
            pnl_container.Controls.Add(panel2);
            pnl_container.Controls.Add(txtSearch);
            pnl_container.Controls.Add(lblSearch);
            pnl_container.Controls.Add(cmbTransactionType);
            pnl_container.Controls.Add(dgvTransactions);
            pnl_container.Dock = DockStyle.Fill;
            pnl_container.Location = new Point(0, 0);
            pnl_container.Name = "pnl_container";
            pnl_container.Size = new Size(844, 461);
            pnl_container.TabIndex = 0;
            pnl_container.Paint += pnl_container_Paint;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkCyan;
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(844, 30);
            panel2.TabIndex = 82;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.Location = new Point(166, 57);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(266, 25);
            txtSearch.TabIndex = 40;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblSearch.Location = new Point(12, 60);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(47, 17);
            lblSearch.TabIndex = 39;
            lblSearch.Text = "Search";
            // 
            // cmbTransactionType
            // 
            cmbTransactionType.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            cmbTransactionType.FormattingEnabled = true;
            cmbTransactionType.Items.AddRange(new object[] { "All", "Purchase", "Sales" });
            cmbTransactionType.Location = new Point(65, 57);
            cmbTransactionType.Name = "cmbTransactionType";
            cmbTransactionType.Size = new Size(95, 25);
            cmbTransactionType.TabIndex = 38;
            cmbTransactionType.SelectedIndexChanged += cmbTransactionType_SelectedIndexChanged_1;
            // 
            // dgvTransactions
            // 
            dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransactions.Location = new Point(12, 102);
            dgvTransactions.Name = "dgvTransactions";
            dgvTransactions.RowTemplate.Height = 25;
            dgvTransactions.Size = new Size(785, 347);
            dgvTransactions.TabIndex = 37;
            // 
            // frmTransactions
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(844, 461);
            Controls.Add(pnl_container);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmTransactions";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Transactions";
            Load += frmTransactions_Load;
            pnl_container.ResumeLayout(false);
            pnl_container.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
            ResumeLayout(false);
        }

        #endregion

        public Panel pnl_container;
        private TextBox txtSearch;
        private Label lblSearch;
        private ComboBox cmbTransactionType;
        public DataGridView dgvTransactions;
        private Panel panel2;
    }
}