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
            pnlFooter = new Panel();
            label3 = new Label();
            lblFooter = new Label();
            menuStripTOP = new MenuStrip();
            usersToolStripMenuItem = new ToolStripMenuItem();
            categoryToolStripMenuItem = new ToolStripMenuItem();
            productsToolStripMenuItem = new ToolStripMenuItem();
            dealerAndCustomerToolStripMenuItem = new ToolStripMenuItem();
            inventoryToolStripMenuItem = new ToolStripMenuItem();
            transactionsToolStripMenuItem = new ToolStripMenuItem();
            lblUser = new Label();
            lblLoggedInUser = new Label();
            pnl_Container = new Panel();
            lblLoggedInUser7 = new Label();
            lblLoggedInUser3 = new Label();
            lblLoggedInUser2 = new Label();
            lblLName = new Label();
            lblFName = new Label();
            lblSHead = new Label();
            label1 = new Label();
            label2 = new Label();
            pnlFooter.SuspendLayout();
            menuStripTOP.SuspendLayout();
            pnl_Container.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.DarkCyan;
            pnlFooter.Controls.Add(label3);
            pnlFooter.Controls.Add(lblFooter);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 544);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(793, 27);
            pnlFooter.TabIndex = 0;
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
            lblFooter.Click += label1_Click;
            // 
            // menuStripTOP
            // 
            menuStripTOP.Items.AddRange(new ToolStripItem[] { usersToolStripMenuItem, categoryToolStripMenuItem, productsToolStripMenuItem, dealerAndCustomerToolStripMenuItem, inventoryToolStripMenuItem, transactionsToolStripMenuItem });
            menuStripTOP.Location = new Point(0, 0);
            menuStripTOP.Name = "menuStripTOP";
            menuStripTOP.Size = new Size(793, 24);
            menuStripTOP.TabIndex = 1;
            menuStripTOP.Text = "menuStrip1";
            menuStripTOP.ItemClicked += menuStripTOP_ItemClicked;
            // 
            // usersToolStripMenuItem
            // 
            usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            usersToolStripMenuItem.Size = new Size(47, 20);
            usersToolStripMenuItem.Text = "Users";
            usersToolStripMenuItem.Click += usersToolStripMenuItem_Click_1;
            // 
            // categoryToolStripMenuItem
            // 
            categoryToolStripMenuItem.Name = "categoryToolStripMenuItem";
            categoryToolStripMenuItem.Size = new Size(75, 20);
            categoryToolStripMenuItem.Text = "Categories";
            categoryToolStripMenuItem.Click += categoryToolStripMenuItem_Click;
            // 
            // productsToolStripMenuItem
            // 
            productsToolStripMenuItem.Name = "productsToolStripMenuItem";
            productsToolStripMenuItem.Size = new Size(66, 20);
            productsToolStripMenuItem.Text = "Products";
            productsToolStripMenuItem.Click += productsToolStripMenuItem_Click;
            // 
            // dealerAndCustomerToolStripMenuItem
            // 
            dealerAndCustomerToolStripMenuItem.Name = "dealerAndCustomerToolStripMenuItem";
            dealerAndCustomerToolStripMenuItem.Size = new Size(140, 20);
            dealerAndCustomerToolStripMenuItem.Text = "Dealers and Customers";
            dealerAndCustomerToolStripMenuItem.Click += dealerAndCustomerToolStripMenuItem_Click;
            // 
            // inventoryToolStripMenuItem
            // 
            inventoryToolStripMenuItem.Name = "inventoryToolStripMenuItem";
            inventoryToolStripMenuItem.Size = new Size(69, 20);
            inventoryToolStripMenuItem.Text = "Inventory";
            inventoryToolStripMenuItem.Click += inventoryToolStripMenuItem_Click;
            // 
            // transactionsToolStripMenuItem
            // 
            transactionsToolStripMenuItem.Name = "transactionsToolStripMenuItem";
            transactionsToolStripMenuItem.Size = new Size(84, 20);
            transactionsToolStripMenuItem.Text = "Transactions";
            transactionsToolStripMenuItem.Click += transactionsToolStripMenuItem_Click;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblUser.Location = new Point(10, 26);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(42, 17);
            lblUser.TabIndex = 2;
            lblUser.Text = "User :";
            // 
            // lblLoggedInUser
            // 
            lblLoggedInUser.AutoSize = true;
            lblLoggedInUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblLoggedInUser.ForeColor = Color.LimeGreen;
            lblLoggedInUser.Location = new Point(50, 26);
            lblLoggedInUser.Name = "lblLoggedInUser";
            lblLoggedInUser.Size = new Size(0, 17);
            lblLoggedInUser.TabIndex = 3;
            // 
            // pnl_Container
            // 
            pnl_Container.BackColor = SystemColors.ScrollBar;
            pnl_Container.Controls.Add(lblLoggedInUser7);
            pnl_Container.Controls.Add(lblLoggedInUser3);
            pnl_Container.Controls.Add(lblLoggedInUser2);
            pnl_Container.Controls.Add(lblLName);
            pnl_Container.Controls.Add(lblFName);
            pnl_Container.Controls.Add(lblSHead);
            pnl_Container.Controls.Add(label1);
            pnl_Container.Controls.Add(label2);
            pnl_Container.Dock = DockStyle.Fill;
            pnl_Container.Location = new Point(0, 24);
            pnl_Container.Name = "pnl_Container";
            pnl_Container.Size = new Size(793, 520);
            pnl_Container.TabIndex = 4;
            pnl_Container.Paint += panel1_Paint;
            // 
            // lblLoggedInUser7
            // 
            lblLoggedInUser7.AutoSize = true;
            lblLoggedInUser7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            lblLoggedInUser7.ForeColor = Color.ForestGreen;
            lblLoggedInUser7.Location = new Point(50, 7);
            lblLoggedInUser7.Name = "lblLoggedInUser7";
            lblLoggedInUser7.Size = new Size(43, 17);
            lblLoggedInUser7.TabIndex = 27;
            lblLoggedInUser7.Text = "label4";
            // 
            // lblLoggedInUser3
            // 
            lblLoggedInUser3.AutoSize = true;
            lblLoggedInUser3.ForeColor = Color.ForestGreen;
            lblLoggedInUser3.Location = new Point(50, 9);
            lblLoggedInUser3.Name = "lblLoggedInUser3";
            lblLoggedInUser3.Size = new Size(0, 15);
            lblLoggedInUser3.TabIndex = 17;
            // 
            // lblLoggedInUser2
            // 
            lblLoggedInUser2.AutoSize = true;
            lblLoggedInUser2.Location = new Point(50, 9);
            lblLoggedInUser2.Name = "lblLoggedInUser2";
            lblLoggedInUser2.Size = new Size(0, 15);
            lblLoggedInUser2.TabIndex = 16;
            // 
            // lblLName
            // 
            lblLName.AutoSize = true;
            lblLName.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblLName.Location = new Point(379, 225);
            lblLName.Name = "lblLName";
            lblLName.Size = new Size(69, 25);
            lblLName.TabIndex = 15;
            lblLName.Text = "STORE";
            // 
            // lblFName
            // 
            lblFName.AutoSize = true;
            lblFName.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            lblFName.Location = new Point(338, 225);
            lblFName.Name = "lblFName";
            lblFName.Size = new Size(49, 25);
            lblFName.TabIndex = 14;
            lblFName.Text = "ANY";
            // 
            // lblSHead
            // 
            lblSHead.AutoSize = true;
            lblSHead.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblSHead.ForeColor = Color.ForestGreen;
            lblSHead.Location = new Point(249, 250);
            lblSHead.Name = "lblSHead";
            lblSHead.Size = new Size(278, 21);
            lblSHead.TabIndex = 13;
            lblSHead.Text = "Billing and Inventory Management";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.LimeGreen;
            label1.Location = new Point(50, 7);
            label1.Name = "label1";
            label1.Size = new Size(0, 17);
            label1.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(10, 7);
            label2.Name = "label2";
            label2.Size = new Size(43, 17);
            label2.TabIndex = 10;
            label2.Text = "User :";
            // 
            // frmAdminDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(793, 571);
            Controls.Add(pnl_Container);
            Controls.Add(lblLoggedInUser);
            Controls.Add(lblUser);
            Controls.Add(pnlFooter);
            Controls.Add(menuStripTOP);
            MainMenuStrip = menuStripTOP;
            Name = "frmAdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard";
            FormClosed += frmAdminDashboard_FormClosed;
            Load += frmAdminDashboard_Load_1;
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            menuStripTOP.ResumeLayout(false);
            menuStripTOP.PerformLayout();
            pnl_Container.ResumeLayout(false);
            pnl_Container.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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