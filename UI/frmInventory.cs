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
    public partial class frmInventory : Form
    {
        public frmInventory()
        {
            InitializeComponent();
        }
        categoriesDAL cdal = new categoriesDAL();
        productsDAL pdal = new productsDAL();

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
        }

        private void frmInventory_Load(object sender, EventArgs e)
        {

        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void btnALL_Click(object sender, EventArgs e)
        {

        }

        private void cmbCategory_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            //Get the category from combobox
            string category = cmbCategory.Text;
            DataTable dt = pdal.DisplayproductsByCategory(category);
            dgvInventory.DataSource = dt;
        }

        private void btnALL_Click_1(object sender, EventArgs e)
        {
            //Display all the products when this button is clicked
            DataTable dt = pdal.Select();
            dgvInventory.DataSource = dt;
        }

        private void pnl_container_Paint(object sender, PaintEventArgs e)
        {
            
        }
    }
}
