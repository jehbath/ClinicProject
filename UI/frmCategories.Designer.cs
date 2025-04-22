using System.Drawing;
using System.Windows.Forms;

namespace Billing_Management.UI
{
    partial class frmCategories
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
            pnl_Container = new Panel();
            panel2 = new Panel();
            txtSearch = new TextBox();
            lblSearch = new Label();
            dgvCategories = new DataGridView();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnAdd = new Button();
            txtDescription = new TextBox();
            txtTitle = new TextBox();
            txtCategoryID = new TextBox();
            lblDescription = new Label();
            lblTitle = new Label();
            lblCategoryID = new Label();
            pnl_Container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // pnl_Container
            // 
            pnl_Container.Controls.Add(panel2);
            pnl_Container.Controls.Add(txtSearch);
            pnl_Container.Controls.Add(lblSearch);
            pnl_Container.Controls.Add(dgvCategories);
            pnl_Container.Controls.Add(btnUpdate);
            pnl_Container.Controls.Add(btnDelete);
            pnl_Container.Controls.Add(btnAdd);
            pnl_Container.Controls.Add(txtDescription);
            pnl_Container.Controls.Add(txtTitle);
            pnl_Container.Controls.Add(txtCategoryID);
            pnl_Container.Controls.Add(lblDescription);
            pnl_Container.Controls.Add(lblTitle);
            pnl_Container.Controls.Add(lblCategoryID);
            pnl_Container.Dock = DockStyle.Fill;
            pnl_Container.Location = new Point(0, 0);
            pnl_Container.Name = "pnl_Container";
            pnl_Container.Size = new Size(808, 376);
            pnl_Container.TabIndex = 0;
            pnl_Container.Paint += pnl_Container_Paint;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkCyan;
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(808, 30);
            panel2.TabIndex = 81;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.Location = new Point(420, 46);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(351, 25);
            txtSearch.TabIndex = 44;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblSearch.Location = new Point(367, 49);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(47, 17);
            lblSearch.TabIndex = 43;
            lblSearch.Text = "Search";
            // 
            // dgvCategories
            // 
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(367, 89);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.RowTemplate.Height = 25;
            dgvCategories.Size = new Size(404, 185);
            dgvCategories.TabIndex = 42;
            dgvCategories.RowHeaderMouseClick += dgvCategories_RowHeaderMouseClick_1;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DarkGoldenrod;
            btnUpdate.FlatStyle = FlatStyle.Popup;
            btnUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(191, 297);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 27);
            btnUpdate.TabIndex = 41;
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
            btnDelete.Location = new Point(272, 297);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 27);
            btnDelete.TabIndex = 40;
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
            btnAdd.Location = new Point(110, 297);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 27);
            btnAdd.TabIndex = 39;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtDescription.Location = new Point(109, 132);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(238, 142);
            txtDescription.TabIndex = 38;
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtTitle.Location = new Point(109, 89);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(238, 25);
            txtTitle.TabIndex = 37;
            // 
            // txtCategoryID
            // 
            txtCategoryID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtCategoryID.Location = new Point(109, 46);
            txtCategoryID.Name = "txtCategoryID";
            txtCategoryID.ReadOnly = true;
            txtCategoryID.Size = new Size(238, 25);
            txtCategoryID.TabIndex = 36;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblDescription.Location = new Point(9, 132);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(74, 17);
            lblDescription.TabIndex = 35;
            lblDescription.Text = "Description";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblTitle.Location = new Point(9, 92);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(32, 17);
            lblTitle.TabIndex = 34;
            lblTitle.Text = "Title";
            // 
            // lblCategoryID
            // 
            lblCategoryID.AutoSize = true;
            lblCategoryID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblCategoryID.Location = new Point(9, 49);
            lblCategoryID.Name = "lblCategoryID";
            lblCategoryID.Size = new Size(77, 17);
            lblCategoryID.TabIndex = 33;
            lblCategoryID.Text = "Category ID";
            // 
            // frmCategories
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(808, 376);
            Controls.Add(pnl_Container);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmCategories";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmCategories";
            Load += frmCategories_Load;
            pnl_Container.ResumeLayout(false);
            pnl_Container.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
        }

        #endregion

        public Panel pnl_Container;
        private TextBox txtSearch;
        private Label lblSearch;
        public DataGridView dgvCategories;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnAdd;
        private TextBox txtDescription;
        private TextBox txtTitle;
        private TextBox txtCategoryID;
        private Label lblDescription;
        private Label lblTitle;
        private Label lblCategoryID;
        private Panel panel2;
    }
}