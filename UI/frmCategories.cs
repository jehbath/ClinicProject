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
    public partial class frmCategories : Form
    {
        public frmCategories()
        {
            InitializeComponent();
        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
        }
        categoriesBLL c = new categoriesBLL();
        categoriesDAL dal = new categoriesDAL();
        userDAL udal = new userDAL();

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }
        public void Clear()
        {
            txtCategoryID.Text = "";
            txtTitle.Text = "";
            txtDescription.Text = "";
            txtSearch.Text = "";
        }

        private void frmCategories_Load(object sender, EventArgs e)
        {
            
        }

        private void dgvCategories_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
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

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            //Get the values from the category form
            c.title = txtTitle.Text;
            c.description = txtDescription.Text;
            c.added_date = DateTime.Now;
            //Getting ID in added by field
            string loggedUser = frmLogin.loggedIn;
            userBLL usr = udal.GetIDFromUsername(loggedUser);
            //Passing the ID of logged in user in added by field
            c.added_by = usr.id;
            if (c.title != "" && c.description != "")
            {
                //Creating boolean method to insert data into database
                bool success = dal.Insert(c);
                //If the category is inserted successfully then the value of success will be true, else  it will be false
                if (success == true)
                {
                    //New category inserted successfully
                    MessageBox.Show("Category added successfully.");
                    Clear();
                    //Refresh data grid view
                    DataTable dt = dal.Select();
                    dgvCategories.DataSource = dt;
                }
                else
                {
                    //Failed to insert new category
                    MessageBox.Show("Failed to add the category.");
                }
            }
            else
            {
                MessageBox.Show("Fill the title and description fields");
            }

        }

        private void dgvCategories_RowHeaderMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            //Finding the row index of the row clicked on data grid view 
            int RowIndex = e.RowIndex;
            txtCategoryID.Text = dgvCategories.Rows[RowIndex].Cells[0].Value.ToString();
            txtTitle.Text = dgvCategories.Rows[RowIndex].Cells[1].Value.ToString();
            txtDescription.Text = dgvCategories.Rows[RowIndex].Cells[2].Value.ToString();
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            string CheckIfCategorySelected = txtCategoryID.Text;
            if (CheckIfCategorySelected == "")
            {
                MessageBox.Show("Select the category you want to update from the table");
            }
            else
            {
                //Get the values from the category form
                c.id = int.Parse(txtCategoryID.Text);
                c.title = txtTitle.Text;
                c.description = txtDescription.Text;
                c.added_date = DateTime.Now;
                //Getting ID in added by field
                string loggedUser = frmLogin.loggedIn;
                userBLL usr = udal.GetIDFromUsername(loggedUser);
                //Passing the ID of logged in user in added by field
                c.added_by = usr.id;
                //Display a message to confirm the update
                string Message = "Are you sure about the update ?";
                string Title = "Update category";
                MessageBoxButtons Buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(Message, Title, Buttons, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    //Creating boolean variable to update categories and check
                    bool success = dal.Update(c);
                    //If the categories updated successfully then the value of success will be true, else it will be false
                    if (success == true)
                    {
                        //Category updated successfully
                        MessageBox.Show("Category updated successfully.");
                        Clear();
                        //Refresh data grid view
                        DataTable dt = dal.Select();
                        dgvCategories.DataSource = dt;
                    }
                    else
                    {
                        //Failed to update category
                        MessageBox.Show("Failed to update the category.");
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
            string CheckIfCategorySelected = txtCategoryID.Text;
            if (CheckIfCategorySelected == "")
            {
                MessageBox.Show("Select the category you want to delete from the table");
            }
            else
            {
                //Get the id of category that we want to delete it
                c.id = int.Parse(txtCategoryID.Text);
                //Display a message to confirm the update
                string Message = "Are you sure about the delete ?";
                string Title = "Delete category";
                MessageBoxButtons Buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(Message, Title, Buttons, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    //Creating boolean variable to delete the category 
                    bool success = dal.Delete(c);
                    //If the category id deleted successfully then the value of success will be true, else will be false
                    if (success == true)
                    {
                        //Category deleted successfully
                        MessageBox.Show("Category deleted successfully.");
                        Clear();
                        //Refreshing data grid view
                        DataTable dt = dal.Select();
                        dgvCategories.DataSource = dt;
                    }
                    else
                    {
                        //Failed to delete category
                        MessageBox.Show("Failed to delete the category.");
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
            //Get the keywords
            string keywords = txtSearch.Text;
            //Filter the categories based on keywords
            if (keywords != null)
            {
                //Used search method to display categories
                DataTable dt = dal.Search(keywords);
                dgvCategories.DataSource = dt;

            }
            else
            {
                //Use select method to display all categories
                DataTable dt = dal.Select();
                dgvCategories.DataSource = dt;
            }
        }

        private void pnl_Container_Paint(object sender, PaintEventArgs e)
        {
            
        }
    }
}
