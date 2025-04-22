using Billing_Management.BLL;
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
    public partial class frmProducts : Form
    {
        public frmProducts()
        {
            InitializeComponent();
        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
        }
        categoriesDAL cdal = new categoriesDAL();
        productsBLL p = new productsBLL();
        productsDAL pdal = new productsDAL();
        userDAL udal = new userDAL();

        private void frmProducts_Load(object sender, EventArgs e)
        {
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }
        public void Clear()
        {
            txtID.Text = "";
            txtName.Text = "";
            cmbCategory.Text = "";
            txtDescription.Text = "";
            txtRate.Text = "";
            txtQty.Text = "";
            txtSearch.Text = "";
        }

        private void dgvProducts_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblRate_Click(object sender, EventArgs e)
        {

        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            string CheckName = txtName.Text;
            string CheckCategory = cmbCategory.Text;
            string CheckRate = txtRate.Text;
            string CheckQty = txtQty.Text;
            if (CheckName != "" && CheckCategory != "" && CheckRate != "" && CheckQty != "")
            {
                bool a = char.IsDigit(CheckRate, 0);
                bool b = char.IsDigit(CheckQty, 0);
                if (a && b == true)
                {
                    //Get the values from the product form
                    p.name = txtName.Text;
                    p.category = cmbCategory.Text;
                    p.description = txtDescription.Text;
                    p.price = decimal.Parse(txtRate.Text);
                    p.qty = decimal.Parse(txtQty.Text);
                    p.added_date = DateTime.Now;
                    //Get the username of logged in user
                    string loggedUsr = frmLogin.loggedIn;
                    userBLL usr = udal.GetIDFromUsername(loggedUsr);
                    p.added_by = usr.id;
                    //Check wether the fields are filled or not
                    //Create boolean variable to check if the product is added successfully or not
                    bool success = pdal.Insert(p);
                    //If the product added successfully then the value of success will be true, else it will be false
                    if (success == true)
                    {
                        //Product inserted successfully 
                        MessageBox.Show("Product added successfully.");
                        //Calling the clear method
                        Clear();
                        //Refresh data grid view
                        DataTable dt = pdal.Select();
                        dgvProducts.DataSource = dt;
                    }
                    else
                    {
                        //Failed to insert product
                        MessageBox.Show("Failed to add the product");
                    }
                }
                else
                {
                    MessageBox.Show("Make sure that the price and qty are numbers.");
                }
            }
            else
            {
                MessageBox.Show("Fill the name, category, rate, and qty fields");
            }
        }

        private void dgvProducts_RowHeaderMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            //Create integer variable to know which product was clicked
            int rowIndex = e.RowIndex;
            //Display the value on respective textboxes
            txtID.Text = dgvProducts.Rows[rowIndex].Cells[0].Value.ToString();
            txtName.Text = dgvProducts.Rows[rowIndex].Cells[1].Value.ToString();
            cmbCategory.Text = dgvProducts.Rows[rowIndex].Cells[2].Value.ToString();
            txtDescription.Text = dgvProducts.Rows[rowIndex].Cells[3].Value.ToString();
            txtRate.Text = dgvProducts.Rows[rowIndex].Cells[4].Value.ToString();
            txtQty.Text = dgvProducts.Rows[rowIndex].Cells[5].Value.ToString();
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            string CheckIfProductSelected = txtID.Text;
            if (CheckIfProductSelected == "")
            {
                MessageBox.Show("Select the product you want to update from the table");
            }
            else
            {
                //Get the values from UI or product form
                p.id = int.Parse(txtID.Text);
                p.name = txtName.Text;
                p.category = cmbCategory.Text;
                p.description = txtDescription.Text;
                p.qty = decimal.Parse(txtQty.Text);
                p.price = decimal.Parse(txtRate.Text);
                p.added_date = DateTime.Now;
                //Getting username of logged in user
                string loggedUsr = frmLogin.loggedIn;
                userBLL usr = udal.GetIDFromUsername(loggedUsr);
                p.added_by = usr.id;
                //Display a message to confirm the update
                string Message = "Are you sure about the update ?";
                string Title = "Update product";
                MessageBoxButtons Buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(Message, Title, Buttons, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    //Create a boolean variable to check if the product is updated or not
                    bool success = pdal.Update(p);
                    //If the product is updated successfully then the value of success will be true, else it will be false
                    if (success == true)
                    {
                        //Product updated successfully
                        MessageBox.Show("Product updated successfully.");
                        Clear();
                        //Refresh the data grid view
                        DataTable dt = pdal.Select();
                        dgvProducts.DataSource = dt;
                    }
                    else
                    {
                        //Failed to update product
                        MessageBox.Show("Failed to update the product");
                    }
                }
                else
                {
                    Clear();
                }
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            string CheckIfProductSelected = txtID.Text;
            if (CheckIfProductSelected == "")
            {
                MessageBox.Show("Select the product you want to delete from the table");
            }
            else
            {
                //Get the ID of the product to be deleted
                p.id = int.Parse(txtID.Text);
                //Display a message to confirm the update
                string Message = "Are you sure about the delete ?";
                string Title = "Delete product";
                MessageBoxButtons Buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(Message, Title, Buttons, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    //Create bool variable to check if the product is deleted or not
                    bool success = pdal.Delete(p);
                    //If the product deleted successfully then the value of success will be true, else it will be false
                    if (success == true)
                    {
                        //Products successfully deleted
                        MessageBox.Show("Product deleted successfully.");
                        Clear();
                        //Refresh data grid view
                        DataTable dt = pdal.Select();
                        dgvProducts.DataSource = dt;
                    }
                    else
                    {
                        //Failed to delete product
                        MessageBox.Show("Failed to delete the product.");
                    }
                }
                else
                {
                    Clear();
                }
            }
        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            //Get the keywords from the form
            string keywords = txtSearch.Text;
            //Check the keywords if its null or not
            if (keywords != null)
            {
                //Search the products
                DataTable dt = pdal.Search(keywords);
                dgvProducts.DataSource = dt;
            }
            else
            {
                //Display all the product
                DataTable dt = pdal.Select();
                dgvProducts.DataSource = dt;
            }
        }

        private void pnl_container_Paint(object sender, PaintEventArgs e)
        {
            
        }
    }
}
