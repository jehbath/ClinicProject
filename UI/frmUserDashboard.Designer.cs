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
            this.MenuStripTop = new System.Windows.Forms.MenuStrip();
            this.purchaseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dealerAndCustomerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inventoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.testToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnl_container = new System.Windows.Forms.Panel();
            this.lblLoggedInUser7 = new System.Windows.Forms.Label();
            this.lblLoggedInUser1 = new System.Windows.Forms.Label();
            this.lblLoggedInUser3 = new System.Windows.Forms.Label();
            this.lblLoggedInUser2 = new System.Windows.Forms.Label();
            this.lblLName = new System.Windows.Forms.Label();
            this.lblFName = new System.Windows.Forms.Label();
            this.lblSHead = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.MenuStripTop.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnl_container.SuspendLayout();
            this.SuspendLayout();
            // 
            // MenuStripTop
            // 
            this.MenuStripTop.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.purchaseToolStripMenuItem,
            this.salesToolStripMenuItem,
            this.dealerAndCustomerToolStripMenuItem,
            this.inventoryToolStripMenuItem,
            this.testToolStripMenuItem});
            this.MenuStripTop.Location = new System.Drawing.Point(0, 0);
            this.MenuStripTop.Name = "MenuStripTop";
            this.MenuStripTop.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.MenuStripTop.Size = new System.Drawing.Size(1042, 24);
            this.MenuStripTop.TabIndex = 0;
            this.MenuStripTop.Text = "menuStrip1";
            // 
            // purchaseToolStripMenuItem
            // 
            this.purchaseToolStripMenuItem.Name = "purchaseToolStripMenuItem";
            this.purchaseToolStripMenuItem.Size = new System.Drawing.Size(67, 20);
            this.purchaseToolStripMenuItem.Text = "Purchase";
            this.purchaseToolStripMenuItem.Click += new System.EventHandler(this.purchaseToolStripMenuItem_Click);
            // 
            // salesToolStripMenuItem
            // 
            this.salesToolStripMenuItem.Name = "salesToolStripMenuItem";
            this.salesToolStripMenuItem.Size = new System.Drawing.Size(45, 20);
            this.salesToolStripMenuItem.Text = "Sales";
            this.salesToolStripMenuItem.Click += new System.EventHandler(this.salesToolStripMenuItem_Click);
            // 
            // dealerAndCustomerToolStripMenuItem
            // 
            this.dealerAndCustomerToolStripMenuItem.Name = "dealerAndCustomerToolStripMenuItem";
            this.dealerAndCustomerToolStripMenuItem.Size = new System.Drawing.Size(130, 20);
            this.dealerAndCustomerToolStripMenuItem.Text = "Dealer and Customer";
            this.dealerAndCustomerToolStripMenuItem.Click += new System.EventHandler(this.dealerAndCustomerToolStripMenuItem_Click);
            // 
            // inventoryToolStripMenuItem
            // 
            this.inventoryToolStripMenuItem.Name = "inventoryToolStripMenuItem";
            this.inventoryToolStripMenuItem.Size = new System.Drawing.Size(69, 20);
            this.inventoryToolStripMenuItem.Text = "Inventory";
            this.inventoryToolStripMenuItem.Click += new System.EventHandler(this.inventoryToolStripMenuItem_Click);
            // 
            // testToolStripMenuItem
            // 
            this.testToolStripMenuItem.Name = "testToolStripMenuItem";
            this.testToolStripMenuItem.Size = new System.Drawing.Size(38, 20);
            this.testToolStripMenuItem.Text = "test";
            this.testToolStripMenuItem.Click += new System.EventHandler(this.testToolStripMenuItem_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.DarkCyan;
            this.pnlFooter.Controls.Add(this.label3);
            this.pnlFooter.Controls.Add(this.lblFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 531);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1042, 23);
            this.pnlFooter.TabIndex = 13;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(4, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 17);
            this.label3.TabIndex = 11;
            this.label3.Text = "Developed by :";
            // 
            // lblFooter
            // 
            this.lblFooter.AutoSize = true;
            this.lblFooter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFooter.ForeColor = System.Drawing.Color.White;
            this.lblFooter.Location = new System.Drawing.Point(89, 4);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(89, 16);
            this.lblFooter.TabIndex = 0;
            this.lblFooter.Text = "therealsnoo";
            // 
            // pnl_container
            // 
            this.pnl_container.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.pnl_container.Controls.Add(this.lblLoggedInUser7);
            this.pnl_container.Controls.Add(this.lblLoggedInUser1);
            this.pnl_container.Controls.Add(this.lblLoggedInUser3);
            this.pnl_container.Controls.Add(this.lblLoggedInUser2);
            this.pnl_container.Controls.Add(this.lblLName);
            this.pnl_container.Controls.Add(this.lblFName);
            this.pnl_container.Controls.Add(this.lblSHead);
            this.pnl_container.Controls.Add(this.label1);
            this.pnl_container.Controls.Add(this.label2);
            this.pnl_container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_container.Location = new System.Drawing.Point(0, 24);
            this.pnl_container.Name = "pnl_container";
            this.pnl_container.Size = new System.Drawing.Size(1042, 507);
            this.pnl_container.TabIndex = 14;
            // 
            // lblLoggedInUser7
            // 
            this.lblLoggedInUser7.AutoSize = true;
            this.lblLoggedInUser7.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblLoggedInUser7.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblLoggedInUser7.Location = new System.Drawing.Point(45, 9);
            this.lblLoggedInUser7.Name = "lblLoggedInUser7";
            this.lblLoggedInUser7.Size = new System.Drawing.Size(43, 17);
            this.lblLoggedInUser7.TabIndex = 26;
            this.lblLoggedInUser7.Text = "label4";
            // 
            // lblLoggedInUser1
            // 
            this.lblLoggedInUser1.AutoSize = true;
            this.lblLoggedInUser1.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblLoggedInUser1.Location = new System.Drawing.Point(45, 10);
            this.lblLoggedInUser1.Name = "lblLoggedInUser1";
            this.lblLoggedInUser1.Size = new System.Drawing.Size(0, 13);
            this.lblLoggedInUser1.TabIndex = 25;
            // 
            // lblLoggedInUser3
            // 
            this.lblLoggedInUser3.AutoSize = true;
            this.lblLoggedInUser3.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblLoggedInUser3.Location = new System.Drawing.Point(45, 10);
            this.lblLoggedInUser3.Name = "lblLoggedInUser3";
            this.lblLoggedInUser3.Size = new System.Drawing.Size(0, 13);
            this.lblLoggedInUser3.TabIndex = 24;
            // 
            // lblLoggedInUser2
            // 
            this.lblLoggedInUser2.AutoSize = true;
            this.lblLoggedInUser2.Location = new System.Drawing.Point(45, 10);
            this.lblLoggedInUser2.Name = "lblLoggedInUser2";
            this.lblLoggedInUser2.Size = new System.Drawing.Size(0, 13);
            this.lblLoggedInUser2.TabIndex = 23;
            // 
            // lblLName
            // 
            this.lblLName.AutoSize = true;
            this.lblLName.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblLName.Location = new System.Drawing.Point(499, 222);
            this.lblLName.Name = "lblLName";
            this.lblLName.Size = new System.Drawing.Size(69, 25);
            this.lblLName.TabIndex = 22;
            this.lblLName.Text = "STORE";
            // 
            // lblFName
            // 
            this.lblFName.AutoSize = true;
            this.lblFName.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.lblFName.Location = new System.Drawing.Point(464, 222);
            this.lblFName.Name = "lblFName";
            this.lblFName.Size = new System.Drawing.Size(49, 25);
            this.lblFName.TabIndex = 21;
            this.lblFName.Text = "ANY";
            // 
            // lblSHead
            // 
            this.lblSHead.AutoSize = true;
            this.lblSHead.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSHead.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblSHead.Location = new System.Drawing.Point(387, 244);
            this.lblSHead.Name = "lblSHead";
            this.lblSHead.Size = new System.Drawing.Size(278, 21);
            this.lblSHead.TabIndex = 20;
            this.lblSHead.Text = "Billing and Inventory Management";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.LimeGreen;
            this.label1.Location = new System.Drawing.Point(45, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 17);
            this.label1.TabIndex = 19;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(10, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 17);
            this.label2.TabIndex = 18;
            this.label2.Text = "User :";
            // 
            // frmUserDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1042, 554);
            this.Controls.Add(this.pnl_container);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.MenuStripTop);
            this.MainMenuStrip = this.MenuStripTop;
            this.Name = "frmUserDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Dashboard";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmUserDashboard_FormClosed);
            this.Load += new System.EventHandler(this.frmUserDashboard_Load);
            this.MenuStripTop.ResumeLayout(false);
            this.MenuStripTop.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.pnl_container.ResumeLayout(false);
            this.pnl_container.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MenuStrip MenuStripTop;
        private ToolStripMenuItem purchaseToolStripMenuItem;
        private ToolStripMenuItem salesToolStripMenuItem;
        private ToolStripMenuItem inventoryToolStripMenuItem;
        private ToolStripMenuItem dealerAndCustomerToolStripMenuItem;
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
        private ToolStripMenuItem testToolStripMenuItem;
    }
}