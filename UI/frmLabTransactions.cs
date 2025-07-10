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
using ClinicProject2.BLL;

namespace ClinicProject2.UI
{
    public partial class frmLabTransactions : Form
    {
        public frmLabTransactions()
        {
            InitializeComponent();
        }
        resultDAL rDAL = new resultDAL();
        malariaDAL mDAL = new malariaDAL();
        DataTable dtTests = new DataTable();
        private void malariaLoad(DataTable dt)
        {
            txtBF.Text = dt.Rows[0][4].ToString();
            txtLCT.Text = dt.Rows[0][5].ToString();
            txtHb.Text = dt.Rows[0][6].ToString();
            txtHbPercent.Text = dt.Rows[0][7].ToString();
            txtTWBC.Text =  dt.Rows[0][8].ToString();
            txtEsr.Text = dt.Rows[0][9].ToString();
            txtRss.Text = dt.Rows[0][10].ToString();
            txtRssPercent.Text = dt.Rows[0][11].ToString();
            txtFbs.Text = dt.Rows[0][12].ToString();
            txtHpp.Text = dt.Rows[0][13].ToString();
            txtUrineHCG.Text = dt.Rows[0][14].ToString();
            txtSerumHCG.Text = dt.Rows[0][15].ToString();
            txturineAcid.Text = dt.Rows[0][16].ToString();
            txtUrineAcidAdd.Text = dt.Rows[0][17].ToString();
            txtUrea.Text = dt.Rows[0][18].ToString();
            txtCreatinine.Text = dt.Rows[0][19].ToString();
            txtBlood.Text = dt.Rows[0][20].ToString();
            txtRh.Text = dt.Rows[0][21].ToString();
            txtSerbatine.Text = dt.Rows[0][22].ToString();
        }
        private void urineAndStoolLoad(DataTable dt, string t)
        {
            if (t == "Urine General")
            {
                txtColor.Text = dt.Rows[0][4].ToString();
                txtReaction.Text = dt.Rows[0][5].ToString();
                txtAlbumin.Text = dt.Rows[0][6].ToString();
                txtSugar.Text = dt.Rows[0][7].ToString();
                txtAcetone.Text = dt.Rows[0][8].ToString();
                txtProtien.Text = dt.Rows[0][9].ToString();
                txtBilePigments.Text = dt.Rows[0][10].ToString();
            }
            else if (t == "Stool General")
            {
                txtColor2.Text = dt.Rows[0][4].ToString();
                txtReaction2.Text = dt.Rows[0][5].ToString();
                txtAlbumin2.Text = dt.Rows[0][6].ToString();
                txtSugar2.Text = dt.Rows[0][7].ToString();
                txtAcetone2.Text = dt.Rows[0][8].ToString();
                txtProtien2.Text = dt.Rows[0][9].ToString();
                txtBilePigments2.Text = dt.Rows[0][10].ToString();
            }
        }
        private void DepositMicroLoad (DataTable dt, string t)
        {
            if (t == "Deposit Examination")
            {
                txtPuscells.Text = dt.Rows[0][4].ToString();
                txtRbcs.Text = dt.Rows[0][5].ToString();
                txtEpithCells.Text = dt.Rows[0][6].ToString();
                txtCast.Text = dt.Rows[0][7].ToString();
                txtCrystals.Text = dt.Rows[0][8].ToString();
                txtCasts.Text = dt.Rows[0][9].ToString();
                txtOva.Text = dt.Rows[0][10].ToString();
                txtWorms.Text = dt.Rows[0][11].ToString();
                txtOthers.Text = dt.Rows[0][12].ToString();
            }
            else if (t == "Microscopic Examination")
            {
                txtPuscells2.Text = dt.Rows[0][4].ToString();
                txtRbcs2.Text = dt.Rows[0][5].ToString();
                txtEpithCells2.Text = dt.Rows[0][6].ToString();
                txtCast2.Text = dt.Rows[0][7].ToString();
                txtCrystals2.Text = dt.Rows[0][8].ToString();
                txtCasts2.Text = dt.Rows[0][9].ToString();
                txtOva2.Text = dt.Rows[0][10].ToString();
                txtWorms2.Text = dt.Rows[0][11].ToString();
                txtOthers2.Text = dt.Rows[0][12].ToString();
            }
        }
        private void entericaAndBrucellaLoad(DataTable dt, string t)
        {
            if (t == "Widal Test for Enterica")
            {
                txtSO.Text = dt.Rows[0][4].ToString();
                txtSBO.Text = dt.Rows[0][5].ToString();
                txtTiter.Text = dt.Rows[0][6].ToString();
            }
            else if (t == "Widal Test for Brucella")
            {
                txtSO2.Text = dt.Rows[0][4].ToString();
                txtSBO2.Text = dt.Rows[0][5].ToString();
                txtTiter2.Text = dt.Rows[0][6].ToString();
            }
        }
        private void btnChoose_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text;
            int result_id;
            DataTable dtOne = new DataTable();
            dtTests.Clear();
            if (keyword == "")
                MessageBox.Show("قم بكتابة رقم الفاتورة");
            else if (int.TryParse(keyword, out result_id))
            {
                dtOne = rDAL.selectResult(result_id);
                if (dtOne.Rows.Count > 0) 
                {
                    txtID.Text = dtOne.Rows[0][0].ToString();
                    txtdeaName.Text = dtOne.Rows[0][2].ToString();
                    string input = dtOne.Rows[0][3].ToString();
                    List<string> tests = new List<string>();
                    tests.AddRange(input.Split('|'));
                    lblType.Text = string.Join(Environment.NewLine + Environment.NewLine, tests);
                    txtOther.Text = dtOne.Rows[0][4].ToString();
                    dtp.Text = dtOne.Rows[0][5].ToString();
                    for (int i = 0; i < 7; i++)
                    {
                        MessageBox.Show("test1");
                        if (tests.Contains("Malaria"))
                        {
                            dtTests = rDAL.selectTest("Malaria", result_id);
                            malariaLoad(dtTests);
                            tests.Remove("Malaria");
                        }
                        else if (tests.Contains("Urine General"))
                        {
                            dtTests = rDAL.selectTest("Urine General", result_id);
                            urineAndStoolLoad(dtTests, "Urine General");
                            tests.Remove("Urine General");
                        }
                        else if (tests.Contains("Stool General"))
                        {
                            dtTests = rDAL.selectTest("Stool General", result_id);
                            urineAndStoolLoad(dtTests, "Stool General");
                            tests.Remove("Stool General");
                        }
                        else if (tests.Contains("Deposit Examination"))
                        {
                            dtTests = rDAL.selectTest("Deposit Examination", result_id);
                            DepositMicroLoad(dtTests, "Deposit Examination");
                            tests.Remove("Deposit Examination");
                        }
                        else if (tests.Contains("Microscopic Examination"))
                        {
                            dtTests = rDAL.selectTest("Microscopic Examination", result_id);
                            DepositMicroLoad(dtTests, "Microscopic Examination");
                            tests.Remove("Microscopic Examination");
                        }
                        else if (tests.Contains("Widal Test for Enterica"))
                        {
                            dtTests = rDAL.selectTest("Widal Test for Enterica", result_id);
                            entericaAndBrucellaLoad(dtTests, "Widal Test for Enterica");
                            tests.Remove("Widal Test for Enterica");
                        }
                        else if (tests.Contains("Widal Test for Brucella"))
                        {
                            dtTests = rDAL.selectTest("Widal Test for Brucella", result_id);
                            entericaAndBrucellaLoad(dtTests, "Widal Test for Brucella");
                            tests.Remove("Widal Test for Brucella");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("لا توجد نتائج لهذا الفحص");
                    txtSearch.Clear();
                }
            }
            else if (!int.TryParse(keyword, out result_id))
            {
                MessageBox.Show("يجب أن يكون رقم الفاتورة رقما");
                txtSearch.Clear();
            }
        }
    }
}