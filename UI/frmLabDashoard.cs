using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Billing_Management.BLL;
using Billing_Management.UI;

namespace ClinicProject2.UI
{
    public partial class frmLabDashoard : Form
    {
        public frmLabDashoard()
        {
            InitializeComponent();
        }

        private void testToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void الفحوصاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTests tests = new frmTests();
            pnl_container.Controls.Clear();
            pnl_container.Controls.Add(tests.pnl_container);
        }
        private void frmLabDashoard_Load(object sender, EventArgs e)
        {
            lblLoggedInUser7.Text = frmLogin.loggedIn;
        }

        private void فحوصاتسابقةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLabTransactions transactions = new frmLabTransactions();
            pnl_container.Controls.Clear();
            pnl_container.Controls.Add(transactions.pnl_container);
        }

        private void frmLabDashoard_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
        }
    }
}
