using System.Drawing;
using System.Windows.Forms;

namespace Billing_Management.UI
{
    partial class frmInventory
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
            btnALL = new Button();
            cmbCategory = new ComboBox();
            lblCategory = new Label();
            dgvInventory = new DataGridView();
            pnl_container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            SuspendLayout();
            // 
            // pnl_container
            // 
            pnl_container.Controls.Add(panel2);
            pnl_container.Controls.Add(btnALL);
            pnl_container.Controls.Add(cmbCategory);
            pnl_container.Controls.Add(lblCategory);
            pnl_container.Controls.Add(dgvInventory);
            pnl_container.Dock = DockStyle.Fill;
            pnl_container.Location = new Point(0, 0);
            pnl_container.Name = "pnl_container";
            pnl_container.Size = new Size(813, 430);
            pnl_container.TabIndex = 0;
            pnl_container.Paint += pnl_container_Paint;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkCyan;
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(813, 27);
            panel2.TabIndex = 82;
            // 
            // btnALL
            // 
            btnALL.BackColor = Color.DarkGoldenrod;
            btnALL.FlatStyle = FlatStyle.Flat;
            btnALL.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnALL.ForeColor = Color.White;
            btnALL.Location = new Point(388, 41);
            btnALL.Name = "btnALL";
            btnALL.Size = new Size(130, 33);
            btnALL.TabIndex = 41;
            btnALL.Text = "Show ALL";
            btnALL.UseVisualStyleBackColor = false;
            btnALL.Click += btnALL_Click_1;
            // 
            // cmbCategory
            // 
            cmbCategory.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(78, 46);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(303, 25);
            cmbCategory.TabIndex = 40;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged_1;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblCategory.Location = new Point(11, 49);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(61, 17);
            lblCategory.TabIndex = 39;
            lblCategory.Text = "Category";
            // 
            // dgvInventory
            // 
            dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventory.Location = new Point(11, 88);
            dgvInventory.Name = "dgvInventory";
            dgvInventory.RowTemplate.Height = 25;
            dgvInventory.Size = new Size(772, 330);
            dgvInventory.TabIndex = 38;
            // 
            // frmInventory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(813, 430);
            Controls.Add(pnl_container);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmInventory";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmInventory";
            Load += frmInventory_Load;
            pnl_container.ResumeLayout(false);
            pnl_container.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        public Panel pnl_container;
        private Button btnALL;
        public ComboBox cmbCategory;
        private Label lblCategory;
        public DataGridView dgvInventory;
        private Panel panel2;
    }
}