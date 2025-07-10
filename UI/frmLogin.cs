using Billing_Management.BLL;
using Billing_Management.DAL;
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
                MessageBox.Show("تم تسجيل الدخول بنجاح !");
                loggedIn = l.username;
                //Need to open respective forms based on user type
                switch (l.user_type)
                {
                    case "آدمن":
                        {
                            //Display Admin dashboard
                            frmAdminDashboard admin = new frmAdminDashboard();
                            admin.Show();
                            this.Hide();
                        }
                        break;

                    case "مستخدم":
                        {
                            //Display User dashboard
                            frmUserDashboard user = new frmUserDashboard();
                            user.Show();
                            this.Hide();

                        }
                        break;
                    case "مختبر":
                        frmLabDashboard dashboard = new frmLabDashboard();
                        dashboard.Show();
                        this.Hide();
                        break;
                    case "دكتور" :
                        frmLabDashboard dashboardd = new frmLabDashboard();
                        this.Hide();
                        break;

                    default:
                        {
                            //Display an error Message !
                            MessageBox.Show("نوع مستخدم خاطئ !");
                        }
                        break;
                }
            }
            else
            {
                //Login Failed
                MessageBox.Show("لم يتم تسجيل الدخول. حاول مجددا !");
            }
        }

        private void pictureBoxClose_Click_1(object sender, EventArgs e)
        {
            //Message to confirm the close
            string Message = "أتريد حقا إغلاق البرنامج ؟";
            string Title = "إغلاق البرنامج";
            MessageBoxButtons Buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(Message, Title, Buttons, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                txtUsername.Text = "";
                txtPassword.Text = "";
                cmbUserType.Text = "";
            }
        }
    }
}