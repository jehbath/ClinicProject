namespace ClinicProject2.UI
{
    partial class frmLabDashboard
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.الفحوصاتToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.الفحوصاتالسابقةToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnl_Container = new System.Windows.Forms.Panel();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.الفحوصاتToolStripMenuItem,
            this.الفحوصاتالسابقةToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.menuStrip1.Size = new System.Drawing.Size(1606, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // الفحوصاتToolStripMenuItem
            // 
            this.الفحوصاتToolStripMenuItem.Name = "الفحوصاتToolStripMenuItem";
            this.الفحوصاتToolStripMenuItem.Size = new System.Drawing.Size(90, 26);
            this.الفحوصاتToolStripMenuItem.Text = "الفحوصات";
            this.الفحوصاتToolStripMenuItem.Click += new System.EventHandler(this.usersToolStripMenuItem_Click);
            // 
            // الفحوصاتالسابقةToolStripMenuItem
            // 
            this.الفحوصاتالسابقةToolStripMenuItem.Name = "الفحوصاتالسابقةToolStripMenuItem";
            this.الفحوصاتالسابقةToolStripMenuItem.Size = new System.Drawing.Size(141, 26);
            this.الفحوصاتالسابقةToolStripMenuItem.Text = "الفحوصات السابقة";
            this.الفحوصاتالسابقةToolStripMenuItem.Click += new System.EventHandler(this.الفحوصاتالسابقةToolStripMenuItem_Click);
            // 
            // pnl_Container
            // 
            this.pnl_Container.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.pnl_Container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Container.ForeColor = System.Drawing.Color.Black;
            this.pnl_Container.Location = new System.Drawing.Point(0, 30);
            this.pnl_Container.Name = "pnl_Container";
            this.pnl_Container.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.pnl_Container.Size = new System.Drawing.Size(1606, 1025);
            this.pnl_Container.TabIndex = 1;
            // 
            // frmLabDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.ClientSize = new System.Drawing.Size(1606, 1055);
            this.Controls.Add(this.pnl_Container);
            this.Controls.Add(this.menuStrip1);
            this.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.MaximizeBox = false;
            this.Name = "frmLabDashboard";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmLabDashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmLabDashboard_FormClosed);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem الفحوصاتToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem الفحوصاتالسابقةToolStripMenuItem;
        private System.Windows.Forms.Panel pnl_Container;
    }
}