using Billing_Management.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicProject2.UI
{
    public partial class frmLabDashboard : Form
    {
        public frmLabDashboard()
        {
            InitializeComponent();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            test2 test = new test2();
            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(test.pnl_container);
        }

        private void الفحوصاتالسابقةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            test1 test = new test1();
            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(test.pnl_container);
        }

        private void frmLabDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
        }
    }
}
