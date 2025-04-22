using Billing_Management.DAL;
using Billing_Management.UI;
using ClinicProject2.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Billing_Management
{
    public partial class frmUserDashboard : Form
    {
        public frmUserDashboard()
        {
            InitializeComponent();
        }
        private void frmUserDashboard_Load(object sender, EventArgs e)
        {
            lblLoggedInUser7.Text = frmLogin.loggedIn;
        }
        private void frmUserDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
        }
        DeaCustDAL dcDal = new DeaCustDAL();

        private void dealerAndCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Size = new Size(693, 410);
            frmDeaCust frmDeaCust = new frmDeaCust();
            //Refresh data grid view
            DataTable dt = dcDal.Select();
            frmDeaCust.dgvDeaCust.DataSource = dt;
            pnl_container.Controls.Clear();
            pnl_container.Controls.Add(frmDeaCust.pnl_container);
        }

        private void purchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPurchaseAndSales frmPurchaseAndSales = new frmPurchaseAndSales();
            frmPurchaseAndSales.lblTop2.Text = "Purchase";
            //Specify the columns for our transaction data table
            frmPurchaseAndSales.transactionDT.Columns.Add("Product Name");
            frmPurchaseAndSales.transactionDT.Columns.Add("Price");
            frmPurchaseAndSales.transactionDT.Columns.Add("Quantity");
            frmPurchaseAndSales.transactionDT.Columns.Add("Total");
            pnl_container.Controls.Clear();
            pnl_container.Controls.Add(frmPurchaseAndSales.pnl_container);
        }

        private void salesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPurchaseAndSales frmPurchaseAndSales = new frmPurchaseAndSales();
            frmPurchaseAndSales.lblTop2.Text = "Sales";
            //Specify the columns for our transaction data table
            frmPurchaseAndSales.transactionDT.Columns.Add("Product Name");
            frmPurchaseAndSales.transactionDT.Columns.Add("Price");
            frmPurchaseAndSales.transactionDT.Columns.Add("Quantity");
            frmPurchaseAndSales.transactionDT.Columns.Add("Total");
            pnl_container.Controls.Clear();
            pnl_container.Controls.Add(frmPurchaseAndSales.pnl_container);
        }
        categoriesDAL cdal = new categoriesDAL();
        productsDAL pdal = new productsDAL();

        private void inventoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInventory frmInventory = new frmInventory();
            //display the category for combobox 
            DataTable cDt = cdal.Select();
            frmInventory.cmbCategory.DataSource = cDt;
            //Give the value and display member for combobox
            frmInventory.cmbCategory.DisplayMember = "title";
            frmInventory.cmbCategory.ValueMember = "title";
            //Display all the products when the form loaded
            DataTable pDt = pdal.Select();
            frmInventory.dgvInventory.DataSource = pDt;
            pnl_container.Controls.Clear();
            pnl_container.Controls.Add(frmInventory.pnl_container);
        }

        private void editTransactionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditTransaction frmEditTransaction = new frmEditTransaction();
            pnl_container.Controls.Clear();
            pnl_container.Controls.Add(frmEditTransaction.pnl_container);
        }

        private void testToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTests frmTests = new frmTests();
            pnl_container.Controls.Clear();
            pnl_container.Controls.Add(frmTests.pnl_container);
        }
    }
}
