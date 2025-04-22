using Billing_Management.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Billing_Management.UI
{
    public partial class frmTransactions : Form
    {
        public frmTransactions()
        {
            InitializeComponent();
        }
        transactionDAL tdal = new transactionDAL();

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
        }

        private void frmTransactions_Load(object sender, EventArgs e)
        {
        }

        private void cmbTransactionType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnALL_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
        }

        private void cmbTransactionType_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            //Get the value from combo box
            string type = cmbTransactionType.Text;
            if (type == "All")
            {
                DataTable dt = tdal.DisplayALLTransactions();
                dgvTransactions.DataSource = dt;
            }
            else
            {
                DataTable dt = tdal.DisplayTransactionByType(type);
                dgvTransactions.DataSource = dt;
            }
        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            //Get the keyword
            string keyword = txtSearch.Text;
            //Check if the keyword has value or not
            if (keyword != "")
            {
                //Passing the keyword into the search method
                DataTable dt = tdal.DisplayTransactionByDcIDandGT(keyword);
                dgvTransactions.DataSource = dt;
            }
            else
            {
                //Display all the transaction
                DataTable dt = tdal.DisplayALLTransactions();
                dgvTransactions.DataSource = dt;
            }
        }

        private void pnl_container_Paint(object sender, PaintEventArgs e)
        {
            
        }
    }
}
