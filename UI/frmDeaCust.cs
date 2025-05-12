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
    public partial class frmDeaCust : Form
    {
        public frmDeaCust()
        {
            InitializeComponent();
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
        }
        DeaCustBLL dc = new DeaCustBLL();
        DeaCustDAL dcDal = new DeaCustDAL();
        userDAL udal = new userDAL();
        private void btnAdd_Click(object sender, EventArgs e)
        {

        }
        public void Clear()
        {
            txtDeaCustID.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            txtContact.Text = "";
            txtSearch.Text = "";
        }

        private void frmDeaCust_Load(object sender, EventArgs e)
        {

        }

        private void dgvDeaCust_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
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

        private void dgvDeaCust_RowHeaderMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            //Get the value from form
            dc.name = txtName.Text;
            dc.email = txtEmail.Text;
            dc.contact = txtContact.Text;
            dc.address = txtAddress.Text;
            dc.added_date = DateTime.Now;
            //Getting the id of logged in user then pass its value 
            string loggedUsr = frmLogin.loggedIn;
            userBLL usr = udal.GetIDFromUsername(loggedUsr);
            dc.added_by = usr.id;
            //Check wether the fields are filled or not
            if (dc.name != "" && dc.contact != "")
            {
                //Creating boolean variable to check if the dealer or customer inserted or not
                bool success = dcDal.Insert(dc);
                if (success == true)
                {
                    MessageBox.Show("تم إضافة المريض بنجاح");
                    Clear();
                    //Refresh data grid view
                    DataTable dt = dcDal.Select();
                    dgvDeaCust.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("فشل في إضافة المريض");
                }
            }
            else
            {
                MessageBox.Show("Fill the name, and contact fields");
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            string CheckIfDcSelected = txtDeaCustID.Text;
            if (CheckIfDcSelected == "")
            {
                MessageBox.Show("Select the dealer or customer you want to update from the table");
            }
            else
            {
                //Get the values from the form
                dc.id = int.Parse(txtDeaCustID.Text);
                dc.name = txtName.Text;
                dc.email = txtEmail.Text;
                dc.contact = txtContact.Text;
                dc.address = txtAddress.Text;
                dc.added_date = DateTime.Now;
                //Getting the id of logged in user then pass its value 
                string loggedUsr = frmLogin.loggedIn;
                userBLL usr = udal.GetIDFromUsername(loggedUsr);
                dc.added_by = usr.id;
                //Display a message to confirm the update
                string Message = "Are you sure about the update ?";
                string Title = "Update category";
                MessageBoxButtons Buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(Message, Title, Buttons, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    //Creating boolean variable to check if the dealer or customer updated or not
                    bool success = dcDal.Update(dc);
                    if (success == true)
                    {
                        MessageBox.Show("تم تحديث بيانات المريض بنجاح");
                        Clear();
                        //Refresh data grid view
                        DataTable dt = dcDal.Select();
                        dgvDeaCust.DataSource = dt;
                    }
                    else
                    {
                        MessageBox.Show("فشل في تحديث بيانات المريض");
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
            string CheckIfDcSelected = txtDeaCustID.Text;
            if (CheckIfDcSelected == "")
            {
                MessageBox.Show("Select the dealer or customer you want to delete from the table");
            }
            else
            {
                //Get the id of the desierd user wanted to delete from the form
                dc.id = int.Parse(txtDeaCustID.Text);
                //Display a message to confirm the update
                string Message = "Are you sure about the delete ?";
                string Title = "Delete category";
                MessageBoxButtons Buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(Message, Title, Buttons, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    //Creating boolean variable to check if the dealer or customer deleted or not
                    bool success = dcDal.Delete(dc);
                    if (success == true)
                    {
                        MessageBox.Show("تم حذف المريض بنجاح");
                        Clear();
                        //Refresh data grid view
                        DataTable dt = dcDal.Select();
                        dgvDeaCust.DataSource = dt;
                    }
                    else
                    {
                        MessageBox.Show("فشل في حذف المريض");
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
            //Get the keyword from text box
            string keyword = txtSearch.Text;
            //Check if the user enter keyword or leave it blank
            if (keyword != null)
            {
                //Search for the dealer or customer
                DataTable dt = dcDal.Search(keyword);
                dgvDeaCust.DataSource = dt;
            }
            else
            {
                //Show all the dealer or customer
                DataTable dt = dcDal.Select();
                dgvDeaCust.DataSource = dt;
            }
        }

        private void dgvDeaCust_RowHeaderMouseClick_2(object sender, DataGridViewCellMouseEventArgs e)
        {
            //int variable to get the identity of row header click
            int rowIndex = e.RowIndex;
            txtDeaCustID.Text = dgvDeaCust.Rows[rowIndex].Cells[0].Value.ToString();
            txtName.Text = dgvDeaCust.Rows[rowIndex].Cells[2].Value.ToString();
            txtEmail.Text = dgvDeaCust.Rows[rowIndex].Cells[3].Value.ToString();
            txtContact.Text = dgvDeaCust.Rows[rowIndex].Cells[4].Value.ToString();
            txtAddress.Text = dgvDeaCust.Rows[rowIndex].Cells[5].Value.ToString();
        }

        private void pnl_container_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
