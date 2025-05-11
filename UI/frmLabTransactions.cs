using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicProject2.DAL;

namespace ClinicProject2.UI
{
    public partial class frmLabTransactions : Form
    {
        public frmLabTransactions()
        {
            InitializeComponent();
        }
        resultDAL rDAL = new resultDAL();

        private void btnChoose_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text;
            int result_id;
            DataTable dtOne = new DataTable();
            DataTable dtTwo = new DataTable();
            if (keyword == "")
                MessageBox.Show("قم بكتابة رقم الفاتورة");
            else if (keyword != "" && cmbTransactionType.SelectedIndex == -1)
            {
                MessageBox.Show("اختر الفحص المطلوب");
            }
            else if (int.TryParse(keyword, out result_id))
            {
                dtOne = rDAL.selectResult(result_id);
                if (dtOne.Rows.Count > 0) 
                {
                    dgvResult.DataSource = dtOne;
                    dgvResult.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    dgvResult.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dtTwo = rDAL.selectTest(cmbTransactionType.SelectedItem.ToString(), result_id);
                    if (dtTwo.Rows.Count > 0)
                    {
                        dgvTransactions.DataSource = dtTwo;
                        dgvTransactions.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                        dgvTransactions.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    }
                    else
                        dgvTransactions.Rows.Clear();
                }
                else
                {
                    MessageBox.Show("لا توجد نتائج لهذا الفحص");
                }
            }
            else if (!int.TryParse(keyword, out result_id))
            {
                MessageBox.Show("يجب أن يكون رقم الفاتورة رقما");
            }
        }
    }
}
