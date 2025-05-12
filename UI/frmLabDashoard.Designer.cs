namespace ClinicProject2.UI
{
    partial class frmLabDashoard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLabDashoard));
            this.label3 = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.MenuStripTop = new System.Windows.Forms.MenuStrip();
            this.الفحوصاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.فحوصاتسابقةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnl_container = new System.Windows.Forms.Panel();
            this.pbClose = new System.Windows.Forms.PictureBox();
            this.lblLoggedInUser7 = new System.Windows.Forms.Label();
            this.lblLoggedInUser3 = new System.Windows.Forms.Label();
            this.lblLoggedInUser2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlFooter.SuspendLayout();
            this.MenuStripTop.SuspendLayout();
            this.pnl_container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbClose)).BeginInit();
            this.SuspendLayout();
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
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.DarkCyan;
            this.pnlFooter.Controls.Add(this.label3);
            this.pnlFooter.Controls.Add(this.lblFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 973);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1374, 27);
            this.pnlFooter.TabIndex = 16;
            // 
            // MenuStripTop
            // 
            this.MenuStripTop.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.MenuStripTop.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.الفحوصاتToolStripMenuItem,
            this.فحوصاتسابقةToolStripMenuItem});
            this.MenuStripTop.Location = new System.Drawing.Point(0, 0);
            this.MenuStripTop.Name = "MenuStripTop";
            this.MenuStripTop.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.MenuStripTop.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.MenuStripTop.Size = new System.Drawing.Size(1374, 24);
            this.MenuStripTop.TabIndex = 15;
            this.MenuStripTop.Text = "menuStrip1";
            // 
            // الفحوصاتToolStripMenuItem
            // 
            this.الفحوصاتToolStripMenuItem.Name = "الفحوصاتToolStripMenuItem";
            this.الفحوصاتToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
            this.الفحوصاتToolStripMenuItem.Text = "الفحوصات";
            this.الفحوصاتToolStripMenuItem.Click += new System.EventHandler(this.الفحوصاتToolStripMenuItem_Click);
            // 
            // فحوصاتسابقةToolStripMenuItem
            // 
            this.فحوصاتسابقةToolStripMenuItem.Name = "فحوصاتسابقةToolStripMenuItem";
            this.فحوصاتسابقةToolStripMenuItem.Size = new System.Drawing.Size(96, 20);
            this.فحوصاتسابقةToolStripMenuItem.Text = "فحوصات سابقة";
            this.فحوصاتسابقةToolStripMenuItem.Click += new System.EventHandler(this.فحوصاتسابقةToolStripMenuItem_Click);
            // 
            // pnl_container
            // 
            this.pnl_container.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.pnl_container.Controls.Add(this.pbClose);
            this.pnl_container.Controls.Add(this.lblLoggedInUser7);
            this.pnl_container.Controls.Add(this.lblLoggedInUser3);
            this.pnl_container.Controls.Add(this.lblLoggedInUser2);
            this.pnl_container.Controls.Add(this.label1);
            this.pnl_container.Controls.Add(this.label2);
            this.pnl_container.Location = new System.Drawing.Point(0, 27);
            this.pnl_container.Name = "pnl_container";
            this.pnl_container.Size = new System.Drawing.Size(1374, 940);
            this.pnl_container.TabIndex = 17;
            // 
            // pbClose
            // 
            this.pbClose.Image = ((System.Drawing.Image)(resources.GetObject("pbClose.Image")));
            this.pbClose.Location = new System.Drawing.Point(491, 306);
            this.pbClose.Name = "pbClose";
            this.pbClose.Size = new System.Drawing.Size(309, 261);
            this.pbClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbClose.TabIndex = 39;
            this.pbClose.TabStop = false;
            // 
            // lblLoggedInUser7
            // 
            this.lblLoggedInUser7.AutoSize = true;
            this.lblLoggedInUser7.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblLoggedInUser7.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblLoggedInUser7.Location = new System.Drawing.Point(1253, 23);
            this.lblLoggedInUser7.Name = "lblLoggedInUser7";
            this.lblLoggedInUser7.Size = new System.Drawing.Size(43, 17);
            this.lblLoggedInUser7.TabIndex = 33;
            this.lblLoggedInUser7.Text = "label4";
            // 
            // lblLoggedInUser3
            // 
            this.lblLoggedInUser3.AutoSize = true;
            this.lblLoggedInUser3.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblLoggedInUser3.Location = new System.Drawing.Point(1324, 23);
            this.lblLoggedInUser3.Name = "lblLoggedInUser3";
            this.lblLoggedInUser3.Size = new System.Drawing.Size(0, 13);
            this.lblLoggedInUser3.TabIndex = 32;
            // 
            // lblLoggedInUser2
            // 
            this.lblLoggedInUser2.AutoSize = true;
            this.lblLoggedInUser2.Location = new System.Drawing.Point(1324, 23);
            this.lblLoggedInUser2.Name = "lblLoggedInUser2";
            this.lblLoggedInUser2.Size = new System.Drawing.Size(0, 13);
            this.lblLoggedInUser2.TabIndex = 31;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.LimeGreen;
            this.label1.Location = new System.Drawing.Point(1324, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 17);
            this.label1.TabIndex = 30;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(1298, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 17);
            this.label2.TabIndex = 29;
            this.label2.Text = ": المستخدم";
            // 
            // frmLabDashoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.ClientSize = new System.Drawing.Size(1374, 1000);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.MenuStripTop);
            this.Controls.Add(this.pnl_container);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "frmLabDashoard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmLabDashoard";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmLabDashoard_FormClosed);
            this.Load += new System.EventHandler(this.frmLabDashoard_Load);
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.MenuStripTop.ResumeLayout(false);
            this.MenuStripTop.PerformLayout();
            this.pnl_container.ResumeLayout(false);
            this.pnl_container.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbClose)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.MenuStrip MenuStripTop;
        private System.Windows.Forms.Panel pnl_container;
        private System.Windows.Forms.ToolStripMenuItem الفحوصاتToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem فحوصاتسابقةToolStripMenuItem;
        private System.Windows.Forms.Label lblLoggedInUser7;
        private System.Windows.Forms.Label lblLoggedInUser3;
        private System.Windows.Forms.Label lblLoggedInUser2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pbClose;
    }
}