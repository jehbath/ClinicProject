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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUserDashboard));
            this.MenuStripTop = new System.Windows.Forms.MenuStrip();
            this.salesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dealerAndCustomerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inventoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnl_container = new System.Windows.Forms.Panel();
            this.lblLoggedInUser7 = new System.Windows.Forms.Label();
            this.lblLoggedInUser1 = new System.Windows.Forms.Label();
            this.lblLoggedInUser3 = new System.Windows.Forms.Label();
            this.lblLoggedInUser2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pbClose = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.MenuStripTop.SuspendLayout();
            this.pnl_container.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbClose)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // MenuStripTop
            // 
            this.MenuStripTop.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salesToolStripMenuItem,
            this.dealerAndCustomerToolStripMenuItem,
            this.inventoryToolStripMenuItem});
            this.MenuStripTop.Location = new System.Drawing.Point(0, 0);
            this.MenuStripTop.Name = "MenuStripTop";
            this.MenuStripTop.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.MenuStripTop.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.MenuStripTop.Size = new System.Drawing.Size(1042, 24);
            this.MenuStripTop.TabIndex = 0;
            this.MenuStripTop.Text = "menuStrip1";
            // 
            // salesToolStripMenuItem
            // 
            this.salesToolStripMenuItem.Name = "salesToolStripMenuItem";
            this.salesToolStripMenuItem.Size = new System.Drawing.Size(41, 20);
            this.salesToolStripMenuItem.Text = "البيع";
            this.salesToolStripMenuItem.Click += new System.EventHandler(this.salesToolStripMenuItem_Click);
            // 
            // dealerAndCustomerToolStripMenuItem
            // 
            this.dealerAndCustomerToolStripMenuItem.Name = "dealerAndCustomerToolStripMenuItem";
            this.dealerAndCustomerToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
            this.dealerAndCustomerToolStripMenuItem.Text = "المرضى";
            this.dealerAndCustomerToolStripMenuItem.Click += new System.EventHandler(this.dealerAndCustomerToolStripMenuItem_Click);
            // 
            // inventoryToolStripMenuItem
            // 
            this.inventoryToolStripMenuItem.Name = "inventoryToolStripMenuItem";
            this.inventoryToolStripMenuItem.Size = new System.Drawing.Size(58, 20);
            this.inventoryToolStripMenuItem.Text = "المخزون";
            this.inventoryToolStripMenuItem.Click += new System.EventHandler(this.inventoryToolStripMenuItem_Click);
            // 
            // pnl_container
            // 
            this.pnl_container.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.pnl_container.Controls.Add(this.pnlFooter);
            this.pnl_container.Controls.Add(this.panel1);
            this.pnl_container.Controls.Add(this.lblLoggedInUser7);
            this.pnl_container.Controls.Add(this.lblLoggedInUser1);
            this.pnl_container.Controls.Add(this.lblLoggedInUser3);
            this.pnl_container.Controls.Add(this.lblLoggedInUser2);
            this.pnl_container.Controls.Add(this.label1);
            this.pnl_container.Controls.Add(this.label2);
            this.pnl_container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_container.Location = new System.Drawing.Point(0, 24);
            this.pnl_container.Name = "pnl_container";
            this.pnl_container.Size = new System.Drawing.Size(1042, 530);
            this.pnl_container.TabIndex = 14;
            // 
            // lblLoggedInUser7
            // 
            this.lblLoggedInUser7.AutoSize = true;
            this.lblLoggedInUser7.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblLoggedInUser7.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblLoggedInUser7.Location = new System.Drawing.Point(920, 21);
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
            this.label2.Location = new System.Drawing.Point(969, 21);
            this.label2.Name = "label2";
            this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label2.Size = new System.Drawing.Size(69, 17);
            this.label2.TabIndex = 18;
            this.label2.Text = "المستخدم :";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.panel1.Controls.Add(this.pbClose);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1042, 530);
            this.panel1.TabIndex = 27;
            // 
            // pbClose
            // 
            this.pbClose.Image = ((System.Drawing.Image)(resources.GetObject("pbClose.Image")));
            this.pbClose.Location = new System.Drawing.Point(347, 126);
            this.pbClose.Name = "pbClose";
            this.pbClose.Size = new System.Drawing.Size(309, 261);
            this.pbClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbClose.TabIndex = 28;
            this.pbClose.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label4.ForeColor = System.Drawing.Color.ForestGreen;
            this.label4.Location = new System.Drawing.Point(916, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 17);
            this.label4.TabIndex = 27;
            this.label4.Text = "label4";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.ForestGreen;
            this.label5.Location = new System.Drawing.Point(987, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 13);
            this.label5.TabIndex = 17;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(987, 18);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 13);
            this.label6.TabIndex = 16;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.LimeGreen;
            this.label7.Location = new System.Drawing.Point(987, 16);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 17);
            this.label7.TabIndex = 11;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(961, 18);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(69, 17);
            this.label8.TabIndex = 10;
            this.label8.Text = ": المستخدم";
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.DarkCyan;
            this.pnlFooter.Controls.Add(this.label3);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 502);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1042, 28);
            this.pnlFooter.TabIndex = 28;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(914, 4);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 17);
            this.label3.TabIndex = 11;
            this.label3.Text = "المطور : محمد صلاح";
            // 
            // frmUserDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1042, 554);
            this.Controls.Add(this.pnl_container);
            this.Controls.Add(this.MenuStripTop);
            this.MainMenuStrip = this.MenuStripTop;
            this.MaximizeBox = false;
            this.Name = "frmUserDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Dashboard";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmUserDashboard_FormClosed);
            this.Load += new System.EventHandler(this.frmUserDashboard_Load);
            this.MenuStripTop.ResumeLayout(false);
            this.MenuStripTop.PerformLayout();
            this.pnl_container.ResumeLayout(false);
            this.pnl_container.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbClose)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MenuStrip MenuStripTop;
        private ToolStripMenuItem salesToolStripMenuItem;
        private ToolStripMenuItem inventoryToolStripMenuItem;
        private ToolStripMenuItem dealerAndCustomerToolStripMenuItem;
        private Panel pnl_container;
        private Label lblLoggedInUser3;
        private Label lblLoggedInUser2;
        private Label label1;
        private Label label2;
        private Label lblLoggedInUser1;
        private Label lblLoggedInUser7;
        private Panel panel1;
        private PictureBox pbClose;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Panel pnlFooter;
        private Label label3;
    }
}