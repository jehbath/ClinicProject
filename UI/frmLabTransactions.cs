using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicProject2.DAL;

namespace ClinicProject2.UI
{
    public partial class frmLabTransactions : Form
    {
        public frmLabTransactions()
        {
            InitializeComponent();
        }
        resultDAL rDAL = new resultDAL();
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text == "")
            {
                dgvTransactions.Rows.Clear();
            }
            else
            {
                if (cmbTransactionType.SelectedItem == "الكل")
                {
                    //s
                }
                else
                {
                }
            }
        }
    }
}
