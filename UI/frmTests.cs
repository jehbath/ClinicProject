using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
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
    }
}
