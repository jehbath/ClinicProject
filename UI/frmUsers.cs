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
    public partial class frmUsers : Form
    {
        public frmUsers()
        {
            InitializeComponent();
        }
        userBLL u = new userBLL();
        userDAL dal = new userDAL();
        private void clear()
        {
            txtUserID.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtEmail.Text = "";
            txtContact.Text = "";
            txtAddress.Text = "";
            cmbGender.Text = "";
            cmbUserType.Text = "";
        }

        private void dgvUsers_RowHeaderMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Get the index of particular row
            int rowIndex = e.RowIndex;
            txtUserID.Text = dgvUsers.Rows[rowIndex].Cells[0].Value.ToString();
            txtFirstName.Text = dgvUsers.Rows[rowIndex].Cells[1].Value.ToString();
            txtLastName.Text = dgvUsers.Rows[rowIndex].Cells[2].Value.ToString();
            txtEmail.Text = dgvUsers.Rows[rowIndex].Cells[3].Value.ToString();
            txtUsername.Text = dgvUsers.Rows[rowIndex].Cells[4].Value.ToString();
            txtPassword.Text = dgvUsers.Rows[rowIndex].Cells[5].Value.ToString();
            txtContact.Text = dgvUsers.Rows[rowIndex].Cells[6].Value.ToString();
            txtAddress.Text = dgvUsers.Rows[rowIndex].Cells[7].Value.ToString();
            cmbGender.Text = dgvUsers.Rows[rowIndex].Cells[8].Value.ToString();
            cmbUserType.Text = dgvUsers.Rows[rowIndex].Cells[9].Value.ToString();
        }

        private void lblUpdate_Click_1(object sender, EventArgs e)
        {
            string CheckIfUserSelected = txtUserID.Text;
            if (CheckIfUserSelected == "")
            {
                MessageBox.Show("اختر المستخدم الذي تريد تحديثه من الجدول");
            }
            else
            {
                // Get the value from the user UI
                u.id = int.Parse((txtUserID.Text));
                u.first_name = txtFirstName.Text;
                u.last_name = txtLastName.Text;
                u.email = txtEmail.Text;
                u.username = txtUsername.Text;
                u.password = txtPassword.Text;
                u.contact = txtContact.Text;
                u.address = txtAddress.Text;
                u.gender = cmbGender.Text;
                u.user_type = cmbUserType.Text;
                u.added_date = DateTime.Now;
                //Getting username of the logged in user
                string loggedUser = frmLogin.loggedIn;
                userBLL usr = dal.GetIDFromUsername(loggedUser);
                u.added_by = usr.id;
                //Display a message to confirm the update
                string Message = "هل أنت متأكد بشأن التحديث ؟";
                string Title = "تحديث مستخدم";
                MessageBoxButtons Buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(Message, Title, Buttons, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    //Updating data into datbase
                    bool success = dal.Update(u);
                    // If the data is successfully updates then success will be true, else will be false 
                    if (success == true)
                    {
                        MessageBox.Show("تم تحديث المستخدم بنجاح");
                        clear();
                        DataTable dt = dal.Select();
                        dgvUsers.DataSource = dt;
                    }
                    else
                    {
                        MessageBox.Show("لم يتم تحديث المستخدم");
                    }
                }
                else
                {
                    clear();
                }
            }
        }

        private void lblDelete_Click_2(object sender, EventArgs e)
        {
            string CheckIfUserSelected = txtUserID.Text;
            if (CheckIfUserSelected == "")
            {
                MessageBox.Show("اختر المستخدم الذي تريد حذفه من الجدول");
            }
            else
            {
                //Getting user ID from the form
                u.id = int.Parse((txtUserID.Text));
                //Display a message to confirm the update
                string Message = "هل أنت متأكد من حذفك للمستخدم ؟";
                string Title = "حذف مستخدم";
                MessageBoxButtons Buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(Message, Title, Buttons, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    bool success = dal.Delete(u);
                    //If date is deleted then the value of success will be true, else will be false 
                    if (success == true)
                    {
                        MessageBox.Show("تم حذف المستخدم بنجاح");
                        clear();
                        DataTable dt = dal.Select();
                        dgvUsers.DataSource = dt;
                    }
                    else
                    {
                        MessageBox.Show("لم يتم حذف المستخدم");
                    }
                }
                else
                {
                    clear();
                }
            }
        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            // Get Keyword from text box
            string Keywords = txtSearch.Text;
            // Check if the keywords has value or not
            if (Keywords != null)
            {
                // show user based on keywords
                DataTable dt = dal.Search(Keywords);
                dgvUsers.DataSource = dt;
            }
            else
            {
                // show all users from the database
                DataTable dt = dal.Select();
                dgvUsers.DataSource = dt;
            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            u.first_name = txtFirstName.Text;
            u.last_name = txtLastName.Text;
            u.email = txtEmail.Text;
            u.username = txtUsername.Text;
            u.password = txtPassword.Text;
            u.contact = txtContact.Text;
            u.address = txtAddress.Text;
            u.gender = cmbGender.Text;
            u.user_type = cmbUserType.Text;
            u.added_date = DateTime.Now;
            //Getting username of the logged in user
            string loggedUser = frmLogin.loggedIn;
            userBLL usr = dal.GetIDFromUsername(loggedUser);
            u.added_by = usr.id;
            if (txtUsername.Text == "" || txtPassword.Text == "" || cmbGender.Text == "" || cmbUserType.Text == "")
            {
                MessageBox.Show("قم بتعبئة خانة اسم المستخدم, كلمة المرور, الجنس, ونوع المستخدم !");
            }
            else
            {
                bool success = dal.Insert(u);
                if (success)
                {
                    MessageBox.Show("تم إضافة المستخدم بنجاح");
                    clear();
                    DataTable dt = dal.Select();
                    dgvUsers.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("خطأ في إضافة المستخدم !");
                }
            }
        }

        private void frmUsers_Load(object sender, EventArgs e)
        {
            DataTable dt = dal.Select();
            dgvUsers.DataSource = dt;
        }
    }
}
