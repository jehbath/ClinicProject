using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicProject2.UI
{
    public partial class frmTests : Form
    {
        public frmTests()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedItem.ToString())
            {
                case "Urine General":
                case "Stool General":
                    frmUrineStool frmUrineStool = new frmUrineStool();
                    pnlTestType.Controls.Clear();
                    pnlTestType.Controls.Add(frmUrineStool.pnl_container);
                    break;
                case "Deposit Examination":
                case "Microscopic Examination":
                    frmDepositMicroscopic frmDepositMicroscopic = new frmDepositMicroscopic();
                    pnlTestType.Controls.Clear();
                    pnlTestType.Controls.Add(frmDepositMicroscopic.pnl_container);
                    break;
                case "Widal Test for Enterica":
                case "Widal Test for Brucella":
                    frmEntericaBrucella frmEntericaBrucella = new frmEntericaBrucella();
                    pnlTestType.Controls.Clear();
                    pnlTestType.Controls.Add(frmEntericaBrucella.pnl_container);
                    break;
            }
        }
    }
}
