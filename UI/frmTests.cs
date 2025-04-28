using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Billing_Management.BLL;
using Billing_Management.DAL;
using Billing_Management.UI;
using ClinicProject2.BLL;
using ClinicProject2.DAL;
using static System.Net.Mime.MediaTypeNames;

namespace ClinicProject2.UI
{
    public partial class frmTests : Form
    {
        public frmTests()
        {
            InitializeComponent();
        }

        private void pnl_container_Paint(object sender, PaintEventArgs e)
        {

        }

        frmMalaria frmMalaria = new frmMalaria();
        frmUrineStool frmUrineStool = new frmUrineStool();
        frmDepositMicroscopic frmDepositMicroscopic = new frmDepositMicroscopic();
        frmEntericaBrucella frmEntericaBrucella = new frmEntericaBrucella();

        private void frmTests_Load(object sender, EventArgs e)
        {
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            clearTests();
            List<string> selectedTests = new List<string>();
            foreach (var test in clbSelected.CheckedItems)
            {
                selectedTests.Add(test.ToString());
            }
            if (selectedTests.Count == 0)
            {
                MessageBox.Show("قم بإختيار فحص واحد على الأقل");
            }
            else
            {
                for (int i = 0; i < selectedTests.Count; i++)
                {
                    if (selectedTests[i] == "Malaria")
                    {
                        visibleMalaria();
                    }
                    else if (selectedTests[i] == "Urine General")
                    {
                        visiblePanels1("Urine General");
                    }
                    else if (selectedTests[i] == "Stool General")
                    {
                        visiblePanels1("Stool General");
                    }
                    else if (selectedTests[i] == "Deposit Examination")
                    {
                        visiblePanels2("Deposit Examination");
                    }
                    else if (selectedTests[i] == "Microscopic Examination")
                    {
                        visiblePanels2("Microscopic Examination");
                    }
                    else if (selectedTests[i] == "Widal Test for Enterica")
                    {
                        visiblePanels3("Widal Test for Enterica");
                    }
                    else
                    {
                        visiblePanels3("Widal Test for Brucella");
                    }
                }
            }
        }
        private void visibleMalaria()
        {
            pnl_malaria.Visible = true;
            lbl_malaria.Visible = true;
        }
        private void visiblePanels1(string testName)
        {
            if (!pnl1.Visible)
            {
                lbl1.Text = testName;
                lbl1.Visible = true;
                pnl1.Visible = true;
            }
            else
            {
                pnl2.Visible = true;
                lbl2.Visible = true;
                lbl2.Text = testName;
            }
        }
        private void visiblePanels2(string testName)
        {
            if (!pnl3.Visible)
            {
                pnl3.Visible = true;
                lbl3.Visible = true;
                lbl3.Text = testName;
            }
            else
            {
                pnl4.Visible = true;
                lbl4.Visible = true;
                lbl4.Text = testName;
            }
        }
        private void visiblePanels3(string testName)
        {
            if (!pnl5.Visible)
            {
                pnl5.Visible = true;
                lbl5.Visible = true;
                lbl5.Text = testName;
            }
            else
            {
                pnl6.Visible = true;
                lbl6.Visible = true;
                lbl6.Text = testName;
            }
        }
        private void clearTests()
        {
            pnl_malaria.Visible = false;
            lbl_malaria.Visible = false;
            pnl1.Visible = false;
            pnl2.Visible = false;
            pnl3.Visible = false;
            pnl4.Visible = false;
            pnl5.Visible = false;
            pnl6.Visible = false;
            lbl1.Visible = false;
            lbl2.Visible = false;
            lbl3.Visible = false;
            lbl4.Visible = false;
            lbl5.Visible = false;
            lbl6.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < clbSelected.Items.Count; i++)
            {
                clbSelected.SetItemChecked(i, false);
            }
            clearTests();
        }

        private void rdOther_CheckedChanged(object sender, EventArgs e)
        {
            if (rdOther.Checked)
            {
                txtOther.Visible = true;
            }
            else
            {
                txtOther.Visible = false;
            }
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < clbSelected.Items.Count; i++)
            {
                clbSelected.SetItemChecked(i, true);
            }
            clearTests();
            visibleMalaria();
            visiblePanels1("Urine General");
            visiblePanels1("Stool General");
            visiblePanels2("Deposit Examination");
            visiblePanels2("Microscopic Examination");
            visiblePanels3("Widal Test for Enterica");
            visiblePanels3("Widal Test for Brucella");
        }

        malariaDAL malariaDAL = new malariaDAL();
        urineStoolDAL urineStoolDAL = new urineStoolDAL();
        depositMicroscopicDAL depositMicroscopicDAL = new depositMicroscopicDAL();
        entericaBrucellaDAL entericaBrucellaDAL = new entericaBrucellaDAL();
        private void button1_Click_1(object sender, EventArgs e)
        {
            resultBLL result = new resultBLL();
            if (txtName.Text == "")
            {
                MessageBox.Show("قم بكتابة اسم المريض, رقمه الوطني, أو رقم الهاتف");
            }
            else
            {
                string deaCustName = txtName.Text;
                DeaCustBLL dc = dcDAL.GetdeacustIDfromname(deaCustName);
                result.dea_cust_id = dc.id;
                result.dea_cust_name = deaCustName;
                string v = DateTime.Now.ToString("dd/MM/yyyy HH:mm tt");
                result.date = v;
                string username = frmLogin.loggedIn;
                userBLL u = uDAL.GetIDFromUsername(username);
                result.added_by = u.id;
                List<string> selectedTests = new List<string>();
                foreach (var test in clbSelected.CheckedItems)
                {
                    selectedTests.Add(test.ToString());
                }
                if (selectedTests.Count == 0)
                {
                    MessageBox.Show("قم بإختيار فحص واحد على الأقل");
                }
                else
                {
                    string strSelectedTests = string.Join("|", selectedTests);
                    result.result_type = strSelectedTests;
                }
                bool x = false;
                bool y = false;
                bool z = false;
                bool a = false;
                for (int i = 0; i < selectedTests.Count; i++)
                {
                    if (selectedTests[i] == "Malaria")
                    {
                        bool check = isAnyTextBoxFilled(pnl_malaria);
                        if (check)
                        {
                            testDetailsMalariaBLL m = new testDetailsMalariaBLL();
                            m.BFMalaria = txtBF.Text;
                            m.LCTHPylori = txtLCT.Text;
                            m.hbPercent = txtHbPercent.Text;
                            m.twbc = txtTWBC.Text;
                            m.esr = txtEsr.Text;
                            m.rrs = txtRss.Text;
                            m.rrsPercent = txtRssPercent.Text;
                            m.fbs = txtFbs.Text;
                            m.hpp = txtHpp.Text;
                            m.uricAcid = txtUrineAcidAdd.Text;
                            m.uricAcidAdd = txturineAcid.Text;
                            m.urea = txtUrea.Text;
                            m.cretatinine = txtCreatinine.Text;
                            m.bloodGrouping = txtBlood.Text;
                            m.rh = txtRh.Text;
                            m.serbatine = txtSerbatine.Text;
                            x = malariaDAL.insertMalaria(m);
                        }
                    }
                    else if (selectedTests[i] == "Urine General")
                    {
                        visiblePanels1("Urine General");
                    }
                    else if (selectedTests[i] == "Stool General")
                    {
                        visiblePanels1("Stool General");
                    }
                    else if (selectedTests[i] == "Deposit Examination")
                    {
                        visiblePanels2("Deposit Examination");
                    }
                    else if (selectedTests[i] == "Microscopic Examination")
                    {
                        visiblePanels2("Microscopic Examination");
                    }
                    else if (selectedTests[i] == "Widal Test for Enterica")
                    {
                        visiblePanels3("Widal Test for Enterica");
                    }
                    else
                    {
                        visiblePanels3("Widal Test for Brucella");
                    }
                }
            }
        }
        DeaCustDAL dcDAL = new DeaCustDAL();
        userDAL uDAL = new userDAL();

        private bool isAnyTextBoxFilled (Panel panel)
        {
            
            foreach (Control control in panel.Controls)
            {
                if (control is TextBox && !String.IsNullOrEmpty(control.Text))
                {
                    return true;
                }
            }
            return false;
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            //Get the keyword from the textbox
            string keyword = txtSearch.Text;
            if (keyword == "")
            {
                //Clear all the text boxes
                txtName.Text = "";
                txtEmail.Text = "";
                txtContact.Text = "";
                txtAddress.Text = "";
                return;
            }
            //Write the code to get the details and set the values on textboxes
            DeaCustBLL dc = dcDAL.SearchDealerCustomerForTransaction(keyword);
            //Now transfer or set the value from deacustBLL to textboxes
            txtName.Text = dc.name;
            txtEmail.Text = dc.email;
            txtContact.Text = dc.contact;
            txtAddress.Text = dc.address;
        }
    }
}
