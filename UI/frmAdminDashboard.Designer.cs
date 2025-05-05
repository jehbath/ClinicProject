using Billing_Management.DAL;
using Billing_Management.UI;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    partial class frmAdminDashboard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();
            this.menuStripTOP = new System.Windows.Forms.MenuStrip();
            this.usersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.categoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dealerAndCustomerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inventoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.transactionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblLoggedInUser = new System.Windows.Forms.Label();
            this.pnl_Container = new System.Windows.Forms.Panel();
            this.lblLoggedInUser7 = new System.Windows.Forms.Label();
            this.lblLoggedInUser3 = new System.Windows.Forms.Label();
            this.lblLoggedInUser2 = new System.Windows.Forms.Label();
            this.lblLName = new System.Windows.Forms.Label();
            this.lblFName = new System.Windows.Forms.Label();
            this.lblSHead = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlFooter.SuspendLayout();
            this.menuStripTOP.SuspendLayout();
            this.pnl_Container.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.DarkCyan;
            this.pnlFooter.Controls.Add(this.label3);
            this.pnlFooter.Controls.Add(this.lblFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 580);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(793, 29);
            this.pnlFooter.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(5, 4);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(131, 23);
            this.label3.TabIndex = 11;
            this.label3.Text = "Developed by :";
            // 
            // lblFooter
            // 
            this.lblFooter.AutoSize = true;
            this.lblFooter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFooter.ForeColor = System.Drawing.Color.White;
            this.lblFooter.Location = new System.Drawing.Point(104, 5);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(107, 20);
            this.lblFooter.TabIndex = 0;
            this.lblFooter.Text = "therealsnoo";
            // 
            // menuStripTOP
            // 
            this.menuStripTOP.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStripTOP.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.usersToolStripMenuItem,
            this.categoryToolStripMenuItem,
            this.productsToolStripMenuItem,
            this.dealerAndCustomerToolStripMenuItem,
            this.inventoryToolStripMenuItem,
            this.transactionsToolStripMenuItem});
            this.menuStripTOP.Location = new System.Drawing.Point(0, 0);
            this.menuStripTOP.Name = "menuStripTOP";
            this.menuStripTOP.Size = new System.Drawing.Size(793, 28);
            this.menuStripTOP.TabIndex = 1;
            this.menuStripTOP.Text = "menuStrip1";
            // 
            // usersToolStripMenuItem
            // 
            this.usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            this.usersToolStripMenuItem.Size = new System.Drawing.Size(58, 24);
            this.usersToolStripMenuItem.Text = "Users";
            // 
            // categoryToolStripMenuItem
            // 
            this.categoryToolStripMenuItem.Name = "categoryToolStripMenuItem";
            this.categoryToolStripMenuItem.Size = new System.Drawing.Size(94, 24);
            this.categoryToolStripMenuItem.Text = "Categories";
            // 
            // productsToolStripMenuItem
            // 
            this.productsToolStripMenuItem.Name = "productsToolStripMenuItem";
            this.productsToolStripMenuItem.Size = new System.Drawing.Size(80, 24);
            this.productsToolStripMenuItem.Text = "Products";
            // 
            // dealerAndCustomerToolStripMenuItem
            // 
            this.dealerAndCustomerToolStripMenuItem.Name = "dealerAndCustomerToolStripMenuItem";
            this.dealerAndCustomerToolStripMenuItem.Size = new System.Drawing.Size(175, 24);
            this.dealerAndCustomerToolStripMenuItem.Text = "Dealers and Customers";
            this.dealerAndCustomerToolStripMenuItem.Click += new System.EventHandler(this.dealerAndCustomerToolStripMenuItem_Click_1);
            // 
            // inventoryToolStripMenuItem
            // 
            this.inventoryToolStripMenuItem.Name = "inventoryToolStripMenuItem";
            this.inventoryToolStripMenuItem.Size = new System.Drawing.Size(84, 24);
            this.inventoryToolStripMenuItem.Text = "Inventory";
            this.inventoryToolStripMenuItem.Click += new System.EventHandler(this.inventoryToolStripMenuItem_Click_1);
            // 
            // transactionsToolStripMenuItem
            // 
            this.transactionsToolStripMenuItem.Name = "transactionsToolStripMenuItem";
            this.transactionsToolStripMenuItem.Size = new System.Drawing.Size(104, 24);
            this.transactionsToolStripMenuItem.Text = "Transactions";
            this.transactionsToolStripMenuItem.Click += new System.EventHandler(this.transactionsToolStripMenuItem_Click_1);
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblUser.Location = new System.Drawing.Point(10, 28);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(53, 23);
            this.lblUser.TabIndex = 2;
            this.lblUser.Text = "User :";
            // 
            // lblLoggedInUser
            // 
            this.lblLoggedInUser.AutoSize = true;
            this.lblLoggedInUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblLoggedInUser.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblLoggedInUser.Location = new System.Drawing.Point(50, 28);
            this.lblLoggedInUser.Name = "lblLoggedInUser";
            this.lblLoggedInUser.Size = new System.Drawing.Size(0, 23);
            this.lblLoggedInUser.TabIndex = 3;
            // 
            // pnl_Container
            // 
            this.pnl_Container.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.pnl_Container.Controls.Add(this.lblLoggedInUser7);
            this.pnl_Container.Controls.Add(this.lblLoggedInUser3);
            this.pnl_Container.Controls.Add(this.lblLoggedInUser2);
            this.pnl_Container.Controls.Add(this.lblLName);
            this.pnl_Container.Controls.Add(this.lblFName);
            this.pnl_Container.Controls.Add(this.lblSHead);
            this.pnl_Container.Controls.Add(this.label1);
            this.pnl_Container.Controls.Add(this.label2);
            this.pnl_Container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Container.Location = new System.Drawing.Point(0, 28);
            this.pnl_Container.Name = "pnl_Container";
            this.pnl_Container.Size = new System.Drawing.Size(793, 552);
            this.pnl_Container.TabIndex = 4;
            // 
            // lblLoggedInUser7
            // 
            this.lblLoggedInUser7.AutoSize = true;
            this.lblLoggedInUser7.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblLoggedInUser7.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblLoggedInUser7.Location = new System.Drawing.Point(50, 7);
            this.lblLoggedInUser7.Name = "lblLoggedInUser7";
            this.lblLoggedInUser7.Size = new System.Drawing.Size(55, 23);
            this.lblLoggedInUser7.TabIndex = 27;
            this.lblLoggedInUser7.Text = "label4";
            // 
            // lblLoggedInUser3
            // 
            this.lblLoggedInUser3.AutoSize = true;
            this.lblLoggedInUser3.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblLoggedInUser3.Location = new System.Drawing.Point(50, 10);
            this.lblLoggedInUser3.Name = "lblLoggedInUser3";
            this.lblLoggedInUser3.Size = new System.Drawing.Size(0, 17);
            this.lblLoggedInUser3.TabIndex = 17;
            // 
            // lblLoggedInUser2
            // 
            this.lblLoggedInUser2.AutoSize = true;
            this.lblLoggedInUser2.Location = new System.Drawing.Point(50, 10);
            this.lblLoggedInUser2.Name = "lblLoggedInUser2";
            this.lblLoggedInUser2.Size = new System.Drawing.Size(0, 17);
            this.lblLoggedInUser2.TabIndex = 16;
            // 
            // lblLName
            // 
            this.lblLName.AutoSize = true;
            this.lblLName.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblLName.Location = new System.Drawing.Point(379, 240);
            this.lblLName.Name = "lblLName";
            this.lblLName.Size = new System.Drawing.Size(87, 32);
            this.lblLName.TabIndex = 15;
            this.lblLName.Text = "STORE";
            // 
            // lblFName
            // 
            this.lblFName.AutoSize = true;
            this.lblFName.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.lblFName.Location = new System.Drawing.Point(338, 240);
            this.lblFName.Name = "lblFName";
            this.lblFName.Size = new System.Drawing.Size(60, 32);
            this.lblFName.TabIndex = 14;
            this.lblFName.Text = "ANY";
            // 
            // lblSHead
            // 
            this.lblSHead.AutoSize = true;
            this.lblSHead.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSHead.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblSHead.Location = new System.Drawing.Point(249, 267);
            this.lblSHead.Name = "lblSHead";
            this.lblSHead.Size = new System.Drawing.Size(343, 28);
            this.lblSHead.TabIndex = 13;
            this.lblSHead.Text = "Billing and Inventory Management";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.LimeGreen;
            this.label1.Location = new System.Drawing.Point(50, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 23);
            this.label1.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(10, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 23);
            this.label2.TabIndex = 10;
            this.label2.Text = "User :";
            // 
            // frmAdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(793, 609);
            this.Controls.Add(this.pnl_Container);
            this.Controls.Add(this.lblLoggedInUser);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.menuStripTOP);
            this.MainMenuStrip = this.menuStripTOP;
            this.Name = "frmAdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard";
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.menuStripTOP.ResumeLayout(false);
            this.menuStripTOP.PerformLayout();
            this.pnl_Container.ResumeLayout(false);
            this.pnl_Container.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void FrmAdminDashboard_Load_1(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void TransactionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void InventoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void DealerAndCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CategoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void ProductsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void UsersToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void Label1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Panel pnlFooter;
        private Label lblFooter;
        private MenuStrip menuStripTOP;
        private ToolStripMenuItem usersToolStripMenuItem;
        private ToolStripMenuItem categoryToolStripMenuItem;
        private ToolStripMenuItem productsToolStripMenuItem;
        private ToolStripMenuItem inventoryToolStripMenuItem;
        private ToolStripMenuItem transactionsToolStripMenuItem;
        private Label lblUser;
        private Label lblLoggedInUser;
        private ToolStripMenuItem dealerAndCustomerToolStripMenuItem;
        private Panel pnl_Container;
        private Label label1;
        private Label label2;
        private Label lblLName;
        private Label lblFName;
        private Label lblSHead;
        private Label lblLoggedInUser2;
        private Label lblLoggedInUser3;
        private Label label3;
        private Label lblLoggedInUser7;
    }
}