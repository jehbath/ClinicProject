using Billing_Management.DAL;
using Billing_Management.UI;
using System;
using System.Data;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class frmAdminDashboard : Form
    {
        public frmAdminDashboard()
        {
            InitializeComponent();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblSHead_Click(object sender, EventArgs e)
        {

        }

        private void lblFName_Click(object sender, EventArgs e)
        {

        }

        private void frmAdminDashboard_Load(object sender, EventArgs e)
        {
        }

        private void frmAdminDashboard_Load_1(object sender, EventArgs e)
        {
            lblLoggedInUser7.Text = frmLogin.loggedIn;
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        userDAL udal = new userDAL();
        private void usersToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmUsers frmUsers = new frmUsers();
            DataTable dt = udal.Select();
            frmUsers.dgvUsers.DataSource = dt;
            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(frmUsers.pnl_container);
        }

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
            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(frmInventory.pnl_container);
        }
        private void categoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCategories frmCategories = new frmCategories();
            //Here we will write the code to display all the categories in the data grid view
            DataTable dt = cdal.Select();
            frmCategories.dgvCategories.DataSource = dt;
            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(frmCategories.pnl_Container);
        }

        private void frmAdminDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
        }
        productsDAL pdal = new productsDAL();
        categoriesDAL cdal = new categoriesDAL();

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmProducts frmProducts = new frmProducts();
            //Creating datatable to hold the categories from database
            DataTable categoriesDT = cdal.Select();
            //Specify data source for category combobox
            frmProducts.cmbCategory.DataSource = categoriesDT;
            //Specify display member and value member for combobox
            frmProducts.cmbCategory.DisplayMember = "title";
            frmProducts.cmbCategory.ValueMember = "title";
            //Load all the products in data grid view
            DataTable dt = pdal.Select();
            frmProducts.dgvProducts.DataSource = dt;
            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(frmProducts.pnl_container);
        }
        DeaCustDAL dcDal = new DeaCustDAL();

        private void dealerAndCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDeaCust frmDeaCust = new frmDeaCust();
            //Refresh data grid view
            DataTable dt = dcDal.Select();
            frmDeaCust.dgvDeaCust.DataSource = dt;
            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(frmDeaCust.pnl_container);
        }
        transactionDAL tdal = new transactionDAL();

        private void transactionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTransactions frmTransactions = new frmTransactions();
            //Add functionallity to display all transactions
            DataTable dt = tdal.DisplayALLTransactions();
            //Passing the value to dgv
            frmTransactions.dgvTransactions.DataSource = dt;
            pnl_Container.Controls.Clear();
            pnl_Container.Controls.Add(frmTransactions.pnl_container);
        }


        private void menuStripTOP_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}