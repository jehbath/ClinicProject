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
    public partial class frmDoctorDashboard : Form
    {
        public frmDoctorDashboard()
        {
            InitializeComponent();
        }

        private void فحوصاتالمرضىToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLabTransactions transactions = new frmLabTransactions();
            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(transactions);
        }

        private void frmDoctorDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
        }
    }
}
