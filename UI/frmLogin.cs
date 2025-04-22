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
using WinFormsApp1;

namespace Billing_Management.UI
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }
        loginBLL l = new loginBLL();
        loginDAL dal = new loginDAL();
        public static string loggedIn;

        private void lblHeader_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            //code to close this form
            this.Close();
        }

        private void lblButton_Click(object sender, EventArgs e)
        {
            l.username = txtUsername.Text.Trim();
            l.password = txtPassword.Text.Trim();
            l.user_type = cmbUserType.Text.Trim();
            // Trim is used to delete whitespaces such as "  Hello world !   " the output will be "Hello World !" because if the user enter "  Mohammed" instead of "Mohammed" it wouldn't recognize in the database 
            //Checking the login credentials
            bool success = dal.loginCheck(l);
            if (success == true)
            {
                //Login Successful
                MessageBox.Show("Login Successful.");
                loggedIn = l.username;
                //Need to open respective forms based on user type
                switch (l.user_type)
                {
                    case "Admin":
                        {
                            //Display Admin dashboard
                            frmAdminDashboard admin = new frmAdminDashboard();
                            admin.Show();
                            this.Hide();
                        }
                        break;

                    case "User":
                        {
                            //Display User dashboard
                            frmUserDashboard user = new frmUserDashboard();
                            user.Show();
                            this.Hide();

                        }
                        break;
                    default:
                        {
                            //Display an error Message !
                            MessageBox.Show("Invalid User Type.");
                        }
                        break;
                }
            }
            else
            {
                //Login Failed
                MessageBox.Show("Login Failed. Try Again");
            }
        }

        private void pictureBoxClose_Click_1(object sender, EventArgs e)
        {
            //Message to confirm the close
            string Message = "Are you sure you want to close the program ?";
            string Title = "Close program";
            MessageBoxButtons Buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(Message, Title, Buttons, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
            else
            {
                txtUsername.Text = "";
                txtPassword.Text = "";
                cmbUserType.Text = "";
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
