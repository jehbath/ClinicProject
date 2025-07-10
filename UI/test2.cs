using Billing_Management.BLL;
using Billing_Management.DAL;
using Billing_Management.UI;
using ClinicProject2.BLL;
using ClinicProject2.DAL;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ClinicProject2.UI
{
    public partial class test2 : Form
    {
        public test2()
        {
            InitializeComponent();
        }

            frmMalaria frmMalaria = new frmMalaria();
            frmUrineStool frmUrineStool = new frmUrineStool();
            frmDepositMicroscopic frmDepositMicroscopic = new frmDepositMicroscopic();
            frmEntericaBrucella frmEntericaBrucella = new frmEntericaBrucella();
            DeaCustDAL dcDAL = new DeaCustDAL();
            userDAL uDAL = new userDAL();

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
            private void clearMalariaPanel()
            {
                foreach (Control control in pnl_malaria.Controls)
                {
                    if (control is TextBox)
                    {
                        control.Text = "";
                    }
                }
            }
            private void clearPnl1()
            {
                foreach (Control control in pnl1.Controls)
                {
                    if (control is TextBox)
                    {
                        control.Text = "";
                    }
                }
            }
            private void clearPnl2()
            {
                foreach (Control control in pnl2.Controls)
                {
                    if (control is TextBox)
                    {
                        control.Text = "";
                    }
                }
            }
            private void clearPnl3()
            {
                foreach (Control control in pnl3.Controls)
                {
                    if (control is TextBox)
                    {
                        control.Text = "";
                    }
                }
            }
            private void clearPnl4()
            {
                foreach (Control control in pnl4.Controls)
                {
                    if (control is TextBox)
                    {
                        control.Text = "";
                    }
                }
            }
            private void clearPnl5()
            {
                foreach (Control control in pnl5.Controls)
                {
                    if (control is TextBox)
                    {
                        control.Text = "";
                    }
                }
            }
            private void clearPnl6()
            {
                foreach (Control control in pnl6.Controls)
                {
                    if (control is TextBox)
                    {
                        control.Text = "";
                    }
                }
            }

            private void clearTests()
            {
                clearMalariaPanel();
                clearPnl1();
                clearPnl2();
                clearPnl3();
                clearPnl4();
                clearPnl5();
                clearPnl6();
                foreach (Control control in panel3.Controls)
                {
                    if ((control is Label || control is Panel) && control.Name != "label78")
                    {
                        control.Visible = false;
                    }
                }
                txtOther.Visible = false;
                rdOther.Checked = false;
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
                clearTests();
                for (int i = 0; i < clbSelected.Items.Count; i++)
                {
                    clbSelected.SetItemChecked(i, true);
                }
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
            resultDAL resultDAL = new resultDAL();
            int resultID;
            DataTable dummyDT = new DataTable();
            private void button1_Click_1(object sender, EventArgs e)
            {
                if (dummyDT.Columns.Count == 0)
                {
                    dummyDT.Columns.Add("T1", typeof(string));
                    dummyDT.Rows.Add("T1");
                }
                string v = DateTime.Now.ToString("dd/MM/yyyy HH:mm tt");
                string deaCustName = txtName.Text;
                DeaCustBLL dc = dcDAL.GetdeacustIDfromname(deaCustName);
                string username = frmLogin.loggedIn;
                userBLL u = uDAL.GetIDFromUsername(username);
                resultBLL result = new resultBLL();
                result.dea_cust_id = dc.id;
                result.dea_cust_name = deaCustName;
                result.date = v;
                result.added_by = u.id;
                bool r = false;
                List<string> selectedTests = new List<string>();
                foreach (var test in clbSelected.CheckedItems)
                {
                    selectedTests.Add(test.ToString());
                }
                if (txtName.Text == "")
                {
                    MessageBox.Show("قم بكتابة اسم المريض, رقمه الوطني, أو رقم الهاتف");
                }
                else if (selectedTests.Count == 0)
                {
                    MessageBox.Show("قم بإختيار فحص واحد على الأقل");
                }
                else if (rdOther.Checked && txtOther.Text == "")
                {
                    MessageBox.Show("Other investigationقم بتعبئة خانة الـ");
                }
                else
                {
                    bool check = false;
                    for (int i = 0; i < selectedTests.Count; i++)
                    {
                        if (selectedTests[i] == "Malaria")
                        {
                            check = isAnyTextBoxFilled(pnl_malaria);
                        }
                        else if (selectedTests[i] == lbl1.Text && lbl1.Visible == true)
                        {
                            check = isAnyTextBoxFilled(pnl1);
                        }
                        else if (selectedTests[i] == lbl2.Text && lbl2.Visible == true)
                        {
                            check = isAnyTextBoxFilled(pnl2);
                        }
                        else if (selectedTests[i] == lbl3.Text && lbl3.Visible == true)
                        {
                            check = isAnyTextBoxFilled(pnl3);
                        }
                        else if (selectedTests[i] == lbl4.Text && lbl4.Visible == true)
                        {
                            check = isAnyTextBoxFilled(pnl4);
                        }
                        else if (selectedTests[i] == lbl5.Text && lbl5.Visible == true)
                        {
                            check = isAnyTextBoxFilled(pnl5);
                        }
                        else if (selectedTests[i] == lbl6.Text && lbl6.Visible == true)
                        {
                            check = isAnyTextBoxFilled(pnl6);
                        }
                    }
                    if (!check)
                    {
                        MessageBox.Show("قم بملء خانة واحدة على الأقل في اللوحات الظاهرة");
                        return;
                    }
                    else
                    {
                        result.otherInvestigation = txtOther.Text;
                        result.result_type = string.Join("|", selectedTests);
                        r = resultDAL.insertResult(result, out resultID);
                        bool x = false;
                        bool y = false;
                        bool z = false;
                        bool a = false;
                        bool b = false;
                        bool c = false;
                        bool d = false;
                        int counter = 0;
                        for (int i = 0; i < selectedTests.Count; i++)
                        {
                            if (selectedTests[i] == "Malaria")
                            {
                                testDetailsMalariaBLL m = new testDetailsMalariaBLL();
                                m.result_id = resultID;
                                m.dea_cust_id = dc.id;
                                m.dea_cust_name = deaCustName;
                                m.BFMalaria = txtBF.Text;
                                m.LCTHPylori = txtLCT.Text;
                                m.hb = txtHb.Text;
                                m.hbPercent = txtHbPercent.Text;
                                m.twbc = txtTWBC.Text;
                                m.esr = txtEsr.Text;
                                m.rrs = txtRss.Text;
                                m.rrsPercent = txtRssPercent.Text;
                                m.fbs = txtFbs.Text;
                                m.hpp = txtHpp.Text;
                                m.urineforHCG = txtUrineHCG.Text;
                                m.serumforHCG = txtSerumHCG.Text;
                                m.uricAcid = txturineAcid.Text;
                                m.uricAcidAdd = txtUrineAcidAdd.Text;
                                m.urea = txtUrea.Text;
                                m.cretatinine = txtCreatinine.Text;
                                m.bloodGrouping = txtBlood.Text;
                                m.rh = txtRh.Text;
                                m.serbatine = txtSerbatine.Text;
                                m.date = v;
                                m.added_by = u.id;
                                x = malariaDAL.insertMalaria(m);
                                if (x)
                                {
                                    counter++;
                                }
                                else
                                {
                                    MessageBox.Show("خطأ في إدخال بيانات Malaria");
                                }
                            }
                            else if (selectedTests[i] == lbl1.Text && lbl1.Visible == true)
                            {
                                y = fPanel(u.id, dc.id, deaCustName, lbl1.Text, v);
                                if (y)
                                {
                                    counter++;
                                }
                                else
                                {
                                    MessageBox.Show("خطأ في إدخال بيانات " + lbl1.Text);
                                }
                            }
                            else if (selectedTests[i] == lbl2.Text && lbl2.Visible == true)
                            {
                                z = sPanel(u.id, dc.id, deaCustName, lbl2.Text, v);
                                if (z)
                                {
                                    counter++;
                                }
                                else
                                {
                                    MessageBox.Show("خطأ في إدخال بيانات " + lbl2.Text);
                                }
                            }
                            else if (selectedTests[i] == lbl3.Text && lbl3.Visible == true)
                            {
                                a = tPanel(u.id, dc.id, deaCustName, lbl3.Text, v);
                                if (a)
                                {
                                    counter++;
                                }
                                else
                                {
                                    MessageBox.Show("خطأ في إدخال بيانات " + lbl3.Text);
                                }
                            }
                            else if (selectedTests[i] == lbl4.Text && lbl4.Visible == true)
                            {

                                b = foPanel(u.id, dc.id, deaCustName, lbl4.Text, v);
                                if (b)
                                {
                                    counter++;
                                }
                                else
                                {
                                    MessageBox.Show("خطأ في إدخال بيانات " + lbl4.Text);
                                }
                            }
                            else if (selectedTests[i] == lbl5.Text && lbl5.Visible == true)
                            {
                                c = fiPanel(u.id, dc.id, deaCustName, lbl5.Text, v);
                                if (c)
                                {
                                    counter++;
                                }
                                else
                                {
                                    MessageBox.Show("خطأ في إدخال بيانات " + lbl5.Text);
                                }
                            }
                            else if (selectedTests[i] == lbl6.Text && lbl6.Visible == true)
                            {
                                d = siPanel(u.id, dc.id, deaCustName, lbl6.Text, v);
                                if (d)
                                {
                                    counter++;
                                }
                                else
                                {
                                    MessageBox.Show("خطأ في إدخال بيانات " + lbl6.Text);
                                }
                            }
                        }
                        if (counter == selectedTests.Count)
                        {
                            MessageBox.Show("تم إدخال البيانات بنجاح");
                            for (int i = 0; i < clbSelected.Items.Count; i++)
                            {
                                clbSelected.SetItemChecked(i, false);
                            }
                            try
                            {
                                ReportDocument report = new ReportDocument();
                                try
                                {
                                    // قم بوضع اعمدة للجدول الوهمي واضف بيانات وهمية 
                                    string reportPath = Path.Combine(System.Windows.Forms.Application.StartupPath, "LabReport.rpt");
                                    MessageBox.Show(reportPath);
                                    report.Load(reportPath);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("Error: " + ex.Message + "\n" + ex.InnerException);
                                    return;
                                }
                                report.SetDataSource(dummyDT);
                                report.SetParameterValue("date", v);
                                report.SetParameterValue("Patient", txtName.Text);
                                report.SetParameterValue("billnumber", resultID);
                                report.SetParameterValue("otherinvestigation", result.otherInvestigation);
                                for (int i = 0; i < selectedTests.Count; i++)
                                {
                                    if (pnl_malaria.Visible == true)
                                    {
                                        report.SetParameterValue("bfmalaria", txtBF.Text);
                                        report.SetParameterValue("lctpylori", txtLCT.Text);
                                        report.SetParameterValue("hb", txtHb.Text);
                                        report.SetParameterValue("hbgdl", txtHbPercent.Text);
                                        report.SetParameterValue("twbc", txtTWBC.Text);
                                        report.SetParameterValue("esr", txtEsr.Text);
                                        report.SetParameterValue("rrs", txtRss.Text);
                                        report.SetParameterValue("rrsgdl", txtRssPercent.Text);
                                        report.SetParameterValue("fbs", txtFbs.Text);
                                        report.SetParameterValue("2hpp", txtHpp.Text);
                                        report.SetParameterValue("urineforhcg", txtUrineHCG.Text);
                                        report.SetParameterValue("serumforhcg", txtSerumHCG.Text);
                                        report.SetParameterValue("uricacid", txturineAcid.Text);
                                        report.SetParameterValue("uricmgdl", txtUrineAcidAdd.Text);
                                        report.SetParameterValue("urea", txtUrea.Text);
                                        report.SetParameterValue("cretatinine", txtCreatinine.Text);
                                        report.SetParameterValue("blood grouping", txtBlood.Text);
                                        report.SetParameterValue("rh", txtRh.Text);
                                        report.SetParameterValue("serbatine", txtSerbatine.Text);
                                        pnl_malaria.Visible = false;
                                    }
                                    else if (pnl1.Visible == true)
                                    {
                                        if (lbl1.Text == "Urine General")
                                        {
                                            report.SetParameterValue("color1", txtColor.Text);
                                            report.SetParameterValue("reaction1", txtReaction.Text);
                                            report.SetParameterValue("albumin1", txtAlbumin.Text);
                                            report.SetParameterValue("sugar1", txtSugar.Text);
                                            report.SetParameterValue("acetone1", txtAcetone.Text);
                                            report.SetParameterValue("protein1", txtProtien.Text);
                                            report.SetParameterValue("bilepigements1", txtBilePigments.Text);
                                        }
                                        else if (lbl1.Text == "Stool General")
                                        {
                                            report.SetParameterValue("color2", txtColor.Text);
                                            report.SetParameterValue("reaction2", txtReaction.Text);
                                            report.SetParameterValue("albumin2", txtAlbumin.Text);
                                            report.SetParameterValue("sugar2", txtSugar.Text);
                                            report.SetParameterValue("acetone2", txtAcetone.Text);
                                            report.SetParameterValue("protein2", txtProtien.Text);
                                            report.SetParameterValue("bilepigements2", txtBilePigments.Text);
                                        }
                                        pnl1.Visible = false;
                                    }
                                    else if (pnl2.Visible == true)
                                    {
                                        if (lbl2.Text == "Urine General")
                                        {
                                            report.SetParameterValue("color1", txtColor2.Text);
                                            report.SetParameterValue("reaction1", txtReaction2.Text);
                                            report.SetParameterValue("albumin1", txtAlbumin2.Text);
                                            report.SetParameterValue("sugar1", txtSugar2.Text);
                                            report.SetParameterValue("acetone1", txtAcetone2.Text);
                                            report.SetParameterValue("protein1", txtProtien2.Text);
                                            report.SetParameterValue("bilepigements1", txtBilePigments2.Text);
                                        }
                                        else if (lbl2.Text == "Stool General")
                                        {
                                            report.SetParameterValue("color2", txtColor2.Text);
                                            report.SetParameterValue("reaction2", txtReaction2.Text);
                                            report.SetParameterValue("albumin2", txtAlbumin2.Text);
                                            report.SetParameterValue("sugar2", txtSugar2.Text);
                                            report.SetParameterValue("acetone2", txtAcetone2.Text);
                                            report.SetParameterValue("protein2", txtProtien2.Text);
                                            report.SetParameterValue("bilepigements2", txtBilePigments2.Text);
                                        }
                                        pnl2.Visible = false;
                                    }
                                    else if (pnl3.Visible == true)
                                    {
                                        if (lbl3.Text == "Deposit Examination")
                                        {
                                            report.SetParameterValue("pscells1", txtPuscells.Text);
                                            report.SetParameterValue("rbcs1", txtRbcs.Text);
                                            report.SetParameterValue("epithcells1", txtEpithCells.Text);
                                            report.SetParameterValue("cast1", txtCast.Text);
                                            report.SetParameterValue("crystal1", txtCrystals.Text);
                                            report.SetParameterValue("casts1", txtCasts.Text);
                                            report.SetParameterValue("ova1", txtOva.Text);
                                            report.SetParameterValue("worms1", txtWorms.Text);
                                            report.SetParameterValue("others1", txtOthers.Text);
                                        }
                                        else
                                        {
                                            report.SetParameterValue("pscells2", txtPuscells.Text);
                                            report.SetParameterValue("rbcs2", txtRbcs.Text);
                                            report.SetParameterValue("epithcells2", txtEpithCells.Text);
                                            report.SetParameterValue("cast2", txtCast.Text);
                                            report.SetParameterValue("crystals2", txtCrystals.Text);
                                            report.SetParameterValue("casts2", txtCasts.Text);
                                            report.SetParameterValue("ova2", txtOva.Text);
                                            report.SetParameterValue("worms2", txtWorms.Text);
                                            report.SetParameterValue("others2", txtOthers.Text);
                                        }
                                        pnl3.Visible = false;
                                    }
                                    else if (pnl4.Visible == true)
                                    {
                                        if (lbl4.Text == "Deposit Examination")
                                        {
                                            report.SetParameterValue("pscells1", txtPuscells2.Text);
                                            report.SetParameterValue("rbcs1", txtRbcs2.Text);
                                            report.SetParameterValue("epithcells1", txtEpithCells2.Text);
                                            report.SetParameterValue("cast1", txtCast2.Text);
                                            report.SetParameterValue("crystal1", txtCrystals2.Text);
                                            report.SetParameterValue("casts1", txtCasts2.Text);
                                            report.SetParameterValue("ova1", txtOva2.Text);
                                            report.SetParameterValue("worms1", txtWorms2.Text);
                                            report.SetParameterValue("others1", txtOthers2.Text);
                                        }
                                        else
                                        {
                                            report.SetParameterValue("pscells2", txtPuscells2.Text);
                                            report.SetParameterValue("rbcs2", txtRbcs2.Text);
                                            report.SetParameterValue("epithcells2", txtEpithCells2.Text);
                                            report.SetParameterValue("cast2", txtCast2.Text);
                                            report.SetParameterValue("crystals2", txtCrystals2.Text);
                                            report.SetParameterValue("casts2", txtCasts2.Text);
                                            report.SetParameterValue("ova2", txtOva2.Text);
                                            report.SetParameterValue("worms2", txtWorms2.Text);
                                            report.SetParameterValue("others2", txtOthers2.Text);
                                        }
                                        pnl4.Visible = false;
                                    }
                                    else if (pnl5.Visible == true)
                                    {
                                        if (lbl5.Text == "Widal Test for Enterica")
                                        {
                                            report.SetParameterValue("styphio1", txtSO.Text);
                                            report.SetParameterValue("styphibo1", txtSBO.Text);
                                            report.SetParameterValue("titer1", txtTiter.Text);
                                        }
                                        else
                                        {
                                            report.SetParameterValue("baborus", txtSO.Text);
                                            report.SetParameterValue("bmeitensis", txtSBO.Text);
                                            report.SetParameterValue("titer2", txtTiter.Text);
                                        }
                                        pnl5.Visible = false;
                                    }
                                    else if (pnl6.Visible == true)
                                    {
                                        if (lbl6.Text == "Widal Test for Enterica")
                                        {
                                            report.SetParameterValue("styphio1", txtSO2.Text);
                                            report.SetParameterValue("styphibo1", txtSBO2.Text);
                                            report.SetParameterValue("titer1", txtTiter2.Text);
                                        }
                                        else
                                        {
                                            report.SetParameterValue("baborus", txtSO2.Text);
                                            report.SetParameterValue("bmeitensis", txtSBO2.Text);
                                            report.SetParameterValue("titer2", txtTiter2.Text);
                                        }
                                        pnl6.Visible = false;
                                    }
                                }

                                // 6. إنشاء نافذة جديدة لعرض التقرير (معاينة)
                                Form previewForm = new Form();

                                // 7. إعداد CrystalReportViewer
                                CrystalReportViewer viewer = new CrystalReportViewer();
                                viewer.Dock = DockStyle.Fill;
                                viewer.ReportSource = report;  // ربط التقرير بـ Viewer
                                viewer.ToolPanelView = ToolPanelViewType.None;  // إخفاء اللوحة الجانبية

                                // 8. تخصيص نافذة المعاينة
                                previewForm.Text = "معاينة الفاتورة";
                                previewForm.WindowState = FormWindowState.Maximized;
                                previewForm.Controls.Add(viewer);

                                // 9. عرض النافذة
                                previewForm.ShowDialog();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }
                            txtSearch.Text = "";
                            clearTests();
                            txtName.Text = "";
                            txtEmail.Text = "";
                            txtContact.Text = "";
                            txtAddress.Text = "";
                            txtOther.Text = "";
                            txtOther.Visible = false;
                            rdOther.Checked = false;
                        }
                        else
                        {
                            MessageBox.Show("خطأ في إدخال جميع البيانات");
                        }
                    }
                }
            }
            private bool fPanel(int userID, int deaCustID, string deaCustName, string label, string date)
            {
                bool isSuccess = false;
                testDetailsUrineBLL u = new testDetailsUrineBLL();
                u.result_id = resultID;
                u.dea_cust_id = deaCustID;
                u.dea_cust_name = deaCustName;
                u.color = txtColor.Text;
                u.reaction = txtReaction.Text;
                u.sugar = txtSugar.Text;
                u.albumin = txtAlbumin.Text;
                u.acetone = txtAcetone.Text;
                u.protien = txtProtien.Text;
                u.bile_pigments = txtBilePigments.Text;
                u.date = date;
                u.added_by = userID;
                if (label == "Urine General")
                {
                    isSuccess = urineStoolDAL.insertUrine(u);
                }
                else
                    isSuccess = urineStoolDAL.insertStool(u);
                return isSuccess;
            }
            private bool sPanel(int userID, int deaCustID, string deaCustName, string label, string date)
            {
                bool isSuccess = false;
                testDetailsUrineBLL u = new testDetailsUrineBLL();
                u.result_id = resultID;
                u.dea_cust_name = deaCustName;
                u.dea_cust_id = deaCustID;
                u.color = txtColor2.Text;
                u.reaction = txtReaction2.Text;
                u.sugar = txtSugar2.Text;
                u.albumin = txtAlbumin2.Text;
                u.acetone = txtAcetone2.Text;
                u.protien = txtProtien2.Text;
                u.bile_pigments = txtBilePigments2.Text;
                u.date = date;
                u.added_by = userID;
                if (label == "Urine General")
                {
                    isSuccess = urineStoolDAL.insertUrine(u);
                }
                else
                    isSuccess = urineStoolDAL.insertStool(u);
                return isSuccess;
            }
            private bool tPanel(int userID, int deaCustID, string deaCustName, string label, string date)
            {
                bool isSuccess = false;
                testDetailDepositBLL d = new testDetailDepositBLL();
                d.result_id = resultID;
                d.dea_cust_name = deaCustName;
                d.dea_cust_id = deaCustID;
                d.pus_cells = txtPuscells.Text;
                d.rbcs = txtRbcs.Text;
                d.epith_cells = txtEpithCells.Text;
                d.cast = txtCast.Text;
                d.ova = txtOva.Text;
                d.crystals = txtCrystals.Text;
                d.casts = txtCasts.Text;
                d.worms = txtWorms.Text;
                d.others = txtOthers.Text;
                d.date = date;
                d.added_by = userID;
                if (label == "Deposit Examination")
                {
                    isSuccess = depositMicroscopicDAL.insertDeposit(d);
                }
                else
                    isSuccess = depositMicroscopicDAL.insertMicroscopic(d);
                return isSuccess;
            }
            private bool foPanel(int userID, int deaCustID, string deaCustName, string label, string date)
            {
                bool isSuccess = false;
                testDetailDepositBLL d = new testDetailDepositBLL();
                d.result_id = resultID;
                d.dea_cust_name = deaCustName;
                d.dea_cust_id = deaCustID;
                d.pus_cells = txtPuscells2.Text;
                d.rbcs = txtRbcs2.Text;
                d.epith_cells = txtEpithCells2.Text;
                d.cast = txtCast2.Text;
                d.ova = txtOva2.Text;
                d.crystals = txtCrystals2.Text;
                d.casts = txtCasts2.Text;
                d.worms = txtWorms2.Text;
                d.others = txtOthers2.Text;
                d.date = date;
                d.added_by = userID;
                if (label == "Deposit Examination")
                {
                    isSuccess = depositMicroscopicDAL.insertDeposit(d);
                }
                else
                    isSuccess = depositMicroscopicDAL.insertMicroscopic(d);
                return isSuccess;
            }
            private bool fiPanel(int userID, int deaCustID, string deaCustName, string label, string date)
            {
                bool isSuccess = false;
                testDetailEntericaBLL e = new testDetailEntericaBLL();
                e.result_id = resultID;
                e.dea_cust_name = deaCustName;
                e.dea_cust_id = deaCustID;
                e.s_typhi_O = txtSO.Text;
                e.s_typhi_BO = txtSBO.Text;
                e.titer = txtTiter.Text;
                e.date = date;
                e.added_by = userID;
                if (label == "Widal Test for Enterica")
                {
                    isSuccess = entericaBrucellaDAL.insertEnterica(e);
                }
                else
                    isSuccess = entericaBrucellaDAL.insertBrucella(e);
                return isSuccess;
            }
            private bool siPanel(int userID, int deaCustID, string deaCustName, string label, string date)
            {
                bool isSuccess = false;
                testDetailEntericaBLL e = new testDetailEntericaBLL();
                e.result_id = resultID;
                e.dea_cust_name = deaCustName;
                e.dea_cust_id = deaCustID;
                e.s_typhi_O = txtSO2.Text;
                e.s_typhi_BO = txtSBO2.Text;
                e.titer = txtTiter2.Text;
                e.date = date;
                e.added_by = userID;
                if (label == "Widal Test for Enterica")
                {
                    isSuccess = entericaBrucellaDAL.insertEnterica(e);
                }
                else
                    isSuccess = entericaBrucellaDAL.insertBrucella(e);
                return isSuccess;
            }
            private bool isAnyTextBoxFilled(Panel panel)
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

        private void lbl3_Click(object sender, EventArgs e)
        {

        }
    }
    }
