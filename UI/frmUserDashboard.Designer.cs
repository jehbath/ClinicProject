using System.Drawing;
using System.Windows.Forms;

namespace Billing_Management
{
    partial class frmUserDashboard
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
            MenuStripTop = new MenuStrip();
            purchaseToolStripMenuItem = new ToolStripMenuItem();
            salesToolStripMenuItem = new ToolStripMenuItem();
            dealerAndCustomerToolStripMenuItem = new ToolStripMenuItem();
            inventoryToolStripMenuItem = new ToolStripMenuItem();
            editTransactionToolStripMenuItem = new ToolStripMenuItem();
            pnlFooter = new Panel();
            label3 = new Label();
            lblFooter = new Label();
            pnl_container = new Panel();
            lblLoggedInUser1 = new Label();
            lblLoggedInUser3 = new Label();
            lblLoggedInUser2 = new Label();
            lblLName = new Label();
            lblFName = new Label();
            lblSHead = new Label();
            label1 = new Label();
            label2 = new Label();
            lblLoggedInUser7 = new Label();
            MenuStripTop.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnl_container.SuspendLayout();
            SuspendLayout();
            // 
            // MenuStripTop
            // 
            MenuStripTop.Items.AddRange(new ToolStripItem[] { purchaseToolStripMenuItem, salesToolStripMenuItem, dealerAndCustomerToolStripMenuItem, inventoryToolStripMenuItem, editTransactionToolStripMenuItem });
            MenuStripTop.Location = new Point(0, 0);
            MenuStripTop.Name = "MenuStripTop";
            MenuStripTop.Size = new Size(1216, 24);
            MenuStripTop.TabIndex = 0;
            MenuStripTop.Text = "menuStrip1";
            // 
            // purchaseToolStripMenuItem
            // 
            purchaseToolStripMenuItem.Name = "purchaseToolStripMenuItem";
            purchaseToolStripMenuItem.Size = new Size(67, 20);
            purchaseToolStripMenuItem.Text = "Purchase";
            purchaseToolStripMenuItem.Click += purchaseToolStripMenuItem_Click;
            // 
            // salesToolStripMenuItem
            // 
            salesToolStripMenuItem.Name = "salesToolStripMenuItem";
            salesToolStripMenuItem.Size = new Size(45, 20);
            salesToolStripMenuItem.Text = "Sales";
            salesToolStripMenuItem.Click += salesToolStripMenuItem_Click;
            // 
            // dealerAndCustomerToolStripMenuItem
            // 
            dealerAndCustomerToolStripMenuItem.Name = "dealerAndCustomerToolStripMenuItem";
            dealerAndCustomerToolStripMenuItem.Size = new Size(130, 20);
            dealerAndCustomerToolStripMenuItem.Text = "Dealer and Customer";
            dealerAndCustomerToolStripMenuItem.Click += dealerAndCustomerToolStripMenuItem_Click;
            // 
            // inventoryToolStripMenuItem
            // 
            inventoryToolStripMenuItem.Name = "inventoryToolStripMenuItem";
            inventoryToolStripMenuItem.Size = new Size(69, 20);
            inventoryToolStripMenuItem.Text = "Inventory";
            inventoryToolStripMenuItem.Click += inventoryToolStripMenuItem_Click;
            // 
            // editTransactionToolStripMenuItem
            // 
            editTransactionToolStripMenuItem.Name = "editTransactionToolStripMenuItem";
            editTransactionToolStripMenuItem.Size = new Size(101, 20);
            editTransactionToolStripMenuItem.Text = "Edit transaction";
            editTransactionToolStripMenuItem.Click += editTransactionToolStripMenuItem_Click;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.DarkCyan;
            pnlFooter.Controls.Add(label3);
            pnlFooter.Controls.Add(lblFooter);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 612);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1216, 27);
            pnlFooter.TabIndex = 13;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.White;
            label3.Location = new Point(5, 4);
            label3.Name = "label3";
            label3.Size = new Size(101, 17);
            label3.TabIndex = 11;
            label3.Text = "Developed by :";
            // 
            // lblFooter
            // 
            lblFooter.AutoSize = true;
            lblFooter.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblFooter.ForeColor = Color.White;
            lblFooter.Location = new Point(104, 5);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(89, 16);
            lblFooter.TabIndex = 0;
            lblFooter.Text = "therealsnoo";
            // 
            // pnl_container
            // 
            pnl_container.BackColor = SystemColors.ScrollBar;
            pnl_container.Controls.Add(lblLoggedInUser7);
            pnl_container.Controls.Add(lblLoggedInUser1);
            pnl_container.Controls.Add(lblLoggedInUser3);
            pnl_container.Controls.Add(lblLoggedInUser2);
            pnl_container.Controls.Add(lblLName);
            pnl_container.Controls.Add(lblFName);
            pnl_container.Controls.Add(lblSHead);
            pnl_container.Controls.Add(label1);
            pnl_container.Controls.Add(label2);
            pnl_container.Dock = DockStyle.Fill;
            pnl_container.Location = new Point(0, 24);
            pnl_container.Name = "pnl_container";
            pnl_container.Size = new Size(1216, 588);
            pnl_container.TabIndex = 14;
            // 
            // lblLoggedInUser1
            // 
            lblLoggedInUser1.AutoSize = true;
            lblLoggedInUser1.ForeColor = Color.ForestGreen;
            lblLoggedInUser1.Location = new Point(52, 12);
            lblLoggedInUser1.Name = "lblLoggedInUser1";
            lblLoggedInUser1.Size = new Size(0, 15);
            lblLoggedInUser1.TabIndex = 25;
            // 
            // lblLoggedInUser3
            // 
            lblLoggedInUser3.AutoSize = true;
            lblLoggedInUser3.ForeColor = Color.ForestGreen;
            lblLoggedInUser3.Location = new Point(52, 12);
            lblLoggedInUser3.Name = "lblLoggedInUser3";
            lblLoggedInUser3.Size = new Size(0, 15);
            lblLoggedInUser3.TabIndex = 24;
            // 
            // lblLoggedInUser2
            // 
            lblLoggedInUser2.AutoSize = true;
            lblLoggedInUser2.Location = new Point(52, 12);
            lblLoggedInUser2.Name = "lblLoggedInUser2";
            lblLoggedInUser2.Size = new Size(0, 15);
            lblLoggedInUser2.TabIndex = 23;
            // 
            // lblLName
            // 
            lblLName.AutoSize = true;
            lblLName.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblLName.Location = new Point(582, 256);
            lblLName.Name = "lblLName";
            lblLName.Size = new Size(69, 25);
            lblLName.TabIndex = 22;
            lblLName.Text = "STORE";
            // 
            // lblFName
            // 
            lblFName.AutoSize = true;
            lblFName.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblFName.Location = new Point(541, 256);
            lblFName.Name = "lblFName";
            lblFName.Size = new Size(49, 25);
            lblFName.TabIndex = 21;
            lblFName.Text = "ANY";
            // 
            // lblSHead
            // 
            lblSHead.AutoSize = true;
            lblSHead.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblSHead.ForeColor = Color.ForestGreen;
            lblSHead.Location = new Point(452, 281);
            lblSHead.Name = "lblSHead";
            lblSHead.Size = new Size(278, 21);
            lblSHead.TabIndex = 20;
            lblSHead.Text = "Billing and Inventory Management";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.LimeGreen;
            label1.Location = new Point(52, 10);
            label1.Name = "label1";
            label1.Size = new Size(0, 17);
            label1.TabIndex = 19;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(12, 10);
            label2.Name = "label2";
            label2.Size = new Size(43, 17);
            label2.TabIndex = 18;
            label2.Text = "User :";
            // 
            // lblLoggedInUser7
            // 
            lblLoggedInUser7.AutoSize = true;
            lblLoggedInUser7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblLoggedInUser7.ForeColor = Color.ForestGreen;
            lblLoggedInUser7.Location = new Point(52, 10);
            lblLoggedInUser7.Name = "lblLoggedInUser7";
            lblLoggedInUser7.Size = new Size(43, 17);
            lblLoggedInUser7.TabIndex = 26;
            lblLoggedInUser7.Text = "label4";
            // 
            // frmUserDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1216, 639);
            Controls.Add(pnl_container);
            Controls.Add(pnlFooter);
            Controls.Add(MenuStripTop);
            MainMenuStrip = MenuStripTop;
            Name = "frmUserDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User Dashboard";
            FormClosed += frmUserDashboard_FormClosed;
            Load += frmUserDashboard_Load;
            MenuStripTop.ResumeLayout(false);
            MenuStripTop.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            pnl_container.ResumeLayout(false);
            pnl_container.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip MenuStripTop;
        private ToolStripMenuItem purchaseToolStripMenuItem;
        private ToolStripMenuItem salesToolStripMenuItem;
        private ToolStripMenuItem inventoryToolStripMenuItem;
        private ToolStripMenuItem dealerAndCustomerToolStripMenuItem;
        private ToolStripMenuItem editTransactionToolStripMenuItem;
        private Panel pnlFooter;
        private Label label3;
        private Label lblFooter;
        private Panel pnl_container;
        private Label lblLoggedInUser3;
        private Label lblLoggedInUser2;
        private Label lblLName;
        private Label lblFName;
        private Label lblSHead;
        private Label label1;
        private Label label2;
        private Label lblLoggedInUser1;
        private Label lblLoggedInUser7;
    }
}