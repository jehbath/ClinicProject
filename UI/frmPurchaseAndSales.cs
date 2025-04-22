using Billing_Management.BLL;
using Billing_Management.DAL;
using DGVPrinterHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using System.IO;
using ClinicProject2;

namespace Billing_Management.UI
{
    public partial class frmPurchaseAndSales : Form
    {
        public frmPurchaseAndSales()
        {
            InitializeComponent();
        }

        DeaCustDAL dcDAL = new DeaCustDAL();
        productsDAL pDAL = new productsDAL();
        userDAL uDAL = new userDAL();
        transactionDAL tDAL = new transactionDAL();
        transactionDetailDAL tdDAL = new transactionDetailDAL();
        public DataTable transactionDT = new DataTable();
        private void frmPurchaseAndSales_Load(object sender, EventArgs e)
        {
            
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtVat_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtPaidAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }

        private void cmbSearchProduct_TextChanged(object sender, EventArgs e)
        {
        }

        private void cmbSearchProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void txtSubTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvAddedProducts_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void btnDiscount_Click(object sender, EventArgs e)
        {

        }

        private void btnVat_Click(object sender, EventArgs e)
        {

        }

        private void dgvAddedProducts_RowDividerDoubleClick(object sender, DataGridViewRowDividerDoubleClickEventArgs e)
        {
        }

        private void dgvAddedProducts_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void txtReturnAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtProductsearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }


        private void btnVat_Click_1(object sender, EventArgs e)
        {
            string value = txtVat.Text;
            if (value == "")
            {
                MessageBox.Show("Enter the VAT first. Try Again");
            }
            else
            {
                //Get the vat in decimal value
                decimal previousGT = decimal.Parse(txtGrandTotal.Text);
                decimal vat = decimal.Parse(txtVat.Text);
                //Calculate the grand total based on this count
                decimal grandTotal = ((100 + vat) / 100) * previousGT;
                //Display the grandtotal in textbox
                txtGrandTotal.Text = grandTotal.ToString();
            }
        }

        private void txtReturnAmount_TextChanged_1(object sender, EventArgs e)
        {
            string CheckValue = txtReturnAmount.Text;
            if (CheckValue == "")
            {
                //Do Nothing
            }
            else
            {
                decimal ReturnAmount = decimal.Parse(txtReturnAmount.Text);
                if (ReturnAmount < 0)
                {
                    txtReturnAmount.ForeColor = Color.Red;
                }
                else if (ReturnAmount == 0)
                {
                    txtReturnAmount.ForeColor = Color.Black;
                }
                else
                {
                    txtReturnAmount.ForeColor = Color.Green;
                }
            }
        }

        private void pnl_container_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void lblTop2_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged_2(object sender, EventArgs e)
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

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            //Created in frmuserdashboard
            /* if (transactionDT.Columns.Count == 0) 
            {
                transactionDT.Columns.Add("ProductName", typeof(string));
                transactionDT.Columns.Add("Rate", typeof(decimal));
                transactionDT.Columns.Add("Qty", typeof(decimal));
                transactionDT.Columns.Add("Total", typeof(decimal));
            }*/
            //Check if the product selected or not 
            string CheckProduct = txtNameProduct.Text;
            string CheckQty = txtQuantity.Text;
            string CheckPurchaseOrSales = lblTop2.Text;
            decimal CheckInventory;
            decimal checkQty2;
            if (CheckProduct == "")
            {
                MessageBox.Show("Select the product first. Try again.");
            }
            else
            {
                if (CheckQty == "" || CheckQty == "0" || CheckQty == "0.0" || CheckQty == "0.00")
                {
                    MessageBox.Show("Enter the quantity.");
                }
                else
                {
                    CheckInventory = decimal.Parse(txtInventory.Text);
                    checkQty2 = decimal.Parse(CheckQty);
                    if (CheckInventory < checkQty2 && CheckPurchaseOrSales == "Sales")
                        //Display an error message
                        MessageBox.Show("Out of this product !");

                    else
                    {
                        //Get product name,rate and quantity customer want to buy
                        string productName = txtNameProduct.Text;
                        decimal Rate = Math.Round(decimal.Parse(txtRate.Text), 2);
                        decimal Qty = decimal.Parse(txtQuantity.Text);
                        decimal Total = Rate * Qty;
                        //Display the subtotal in textbox
                        //Get the total value from textbox
                        decimal subTotal = decimal.Parse(txtSubTotal.Text);
                        subTotal = subTotal + Total;
                        //Add the product to the data grid view
                        transactionDT.Rows.Add(productName, Rate, Qty, Total);
                        //Show in data grid view
                        dgvAddedProducts.DataSource = transactionDT;
                        //Display the subtotal in textbox
                        txtSubTotal.Text = subTotal.ToString();
                        //Clear the textboxes
                        txtProductsearch.Text = "";
                        txtNameProduct.Text = "";
                        txtInventory.Text = "";
                        txtRate.Text = "";
                        txtQuantity.Text = "1";
                    }
                }
            }
        }

        private void txtPaidAmount_TextChanged_1(object sender, EventArgs e)
        {
            string CheckPaidAmount = txtPaidAmount.Text;
            if (CheckPaidAmount == "")
            {
                txtReturnAmount.Text = "";
            }
            else
            {
                if (txtGrandTotal.Text == "")
                {
                    MessageBox.Show("Add product first to calculate the return amount.");
                }
                else
                {
                    bool a = char.IsDigit(CheckPaidAmount, 0);
                    if (a == true)
                    {
                        //Get the paid amount and grandtotal
                        decimal grandTotal = decimal.Parse(txtGrandTotal.Text);
                        decimal paidAmount = Math.Round(decimal.Parse(txtPaidAmount.Text), 2);
                        decimal returnAmount = paidAmount - grandTotal;
                        //Display the return amount as well
                        txtReturnAmount.Text = returnAmount.ToString();
                    }
                    else
                    {
                        MessageBox.Show("Enter a number.");
                    }
                }
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            //Get the values from purchase and sales form first
            transactionsBLL transaction = new transactionsBLL();
            transaction.type = lblTop2.Text;
            //Get the id of dealer or customer
            //Lets get the name of the dealer or customer first
            string deaCustName = txtName.Text;
            DeaCustBLL dc = dcDAL.GetdeacustIDfromname(deaCustName);
            transaction.dea_cust_id = dc.id;
            transaction.dea_cust_name = deaCustName;
            string CheckProductAdded = txtGrandTotal.Text;
            string CheckDiscuont = txtDiscount.Text;
            string CheckVat = txtVat.Text;
            string v = DateTime.Now.ToString("dd/MM/yyyy HH:mm tt");
            //Make sure that the dealer or customer and products added.
            if (deaCustName == "" || CheckProductAdded == "" || CheckVat == "" || CheckDiscuont == "")
            {
                MessageBox.Show("Make sure that you select a dealer or customer, added a product, discount, and VAT. Try again.");
            }
            else
            {
                transaction.grandTotal = Math.Round(decimal.Parse(txtGrandTotal.Text), 2);
                transaction.transaction_date = v;
                transaction.tax = decimal.Parse(txtVat.Text);
                transaction.discount = decimal.Parse(txtDiscount.Text);
                //Get the username of logged in user
                string username = frmLogin.loggedIn;
                userBLL u = uDAL.GetIDFromUsername(username);
                transaction.added_by = u.id;
                transaction.transactionDetails = transactionDT;
                //Create boolean variable and set its default value to false
                bool success = false;
                //Actual code to insert transaction and transaction detail
                int transactionID = -1;
                //Create boolean value and insert transaction
                bool w = tDAL.Insert_Transaction(transaction, out transactionID);
                //Using for loop to insert transaction detail
                for (int i = 0; i < transactionDT.Rows.Count; i++)
                {
                    //Get all the details of product
                    transactionDetailBLL transactionDetail = new transactionDetailBLL();
                    //Get the product name and convert it to id
                    string ProductName = transactionDT.Rows[i][0].ToString();
                    transactionDetail.product_name = ProductName;
                    productsBLL p = pDAL.GetproductIDfromname(ProductName);
                    transactionDetail.price = decimal.Parse(transactionDT.Rows[i][1].ToString());
                    transactionDetail.qty = decimal.Parse(transactionDT.Rows[i][2].ToString());
                    transactionDetail.total = Math.Round(decimal.Parse(transactionDT.Rows[i][3].ToString()), 2);
                    transactionDetail.dea_cust_id = dc.id;
                    transactionDetail.transaction_number = transactionID;
                    transactionDetail.added_date = v;
                    transactionDetail.added_by = u.id;
                    //Here increase or decrease product quantity based on purchase or sales
                    string transactionType = lblTop2.Text;
                    //Lets check wether we are in purchase or sales
                    bool x = false;
                    if (transactionType == "Purchase")
                    {
                        //Increase the product
                        x = pDAL.IncreaseProduct(p.id, transactionDetail.qty);
                    }
                    else if (transactionType == "Sales")
                    {
                        //Decrease the product
                        x = pDAL.DecreaseProduct(p.id, transactionDetail.qty);
                    }
                    //Insert transaction details inside the database
                    bool y = tdDAL.InsertTransactionDetail(transactionDetail);
                    success = w && x && y;
                }

                if (success == true)
                {
                    transactionDT.TableName = "transactionDT";
                    // 1. تحميل التقرير من مجلد المشروع
                    string reportPath = "C:\\Users\\DELL\\source\\repos\\ClinicProject2\\Report.rpt";
                    // 2. إنشاء تقرير جديد
                    ReportDocument report = new ReportDocument();
                    // 3. تحميل التقرير من المسار
                    report.Load(reportPath);

                    // 4. ربط التقرير بـ DataTable (DT)
                    report.SetDataSource(transactionDT);
                    report.SetParameterValue("date", v);
                    report.SetParameterValue("subtotal", txtSubTotal.Text);
                    report.SetParameterValue("discount", txtDiscount.Text);
                    report.SetParameterValue("vat", txtVat.Text);
                    report.SetParameterValue("paid", txtPaidAmount.Text);
                    report.SetParameterValue("return", txtReturnAmount.Text);
                    report.SetParameterValue("total", txtGrandTotal.Text);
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

                    transactionDT.Rows.Clear();
                    dgvAddedProducts.DataSource = null;
                    dgvAddedProducts.Rows.Clear();
                    txtSearch.Text = "";
                    txtName.Text = "";
                    txtEmail.Text = "";
                    txtContact.Text = "";
                    txtAddress.Text = "";
                    txtProductsearch.Text = "";
                    txtNameProduct.Text = "";
                    txtInventory.Text = "";
                    txtRate.Text = "";
                    txtQuantity.Text = "1";
                    txtSubTotal.Text = "0";
                    txtDiscount.Text = "0";
                    txtVat.Text = "0";
                    txtGrandTotal.Text = "0";
                    txtPaidAmount.Text = "";
                    txtReturnAmount.Text = "";
                }
                else
                {
                    //Transaction failed
                    MessageBox.Show("Transaction failed.");
                }
            }
        }

        private void txtSubTotal_TextChanged_1(object sender, EventArgs e)
        {
            //After product has been added and subtotal filled, the next code will automatically fill the grandtotal
            string CurrentSubTotal = txtSubTotal.Text;
            txtGrandTotal.Text = CurrentSubTotal;
        }

        private void dgvAddedProducts_RowHeaderMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            //Get the index of particular row
            int rowIndex = e.RowIndex;
            string ProductName = dgvAddedProducts.Rows[rowIndex].Cells[0].Value.ToString();
            string ProductRate = dgvAddedProducts.Rows[rowIndex].Cells[1].Value.ToString();
            productsBLL p = pDAL.GetProductsForTransaction(ProductName);
            string ProductInventory = p.qty.ToString();
            if (ProductName == "")
            {
                MessageBox.Show("There is no product to edit !");
            }
            else
            {
                decimal ProductQty = decimal.Parse(dgvAddedProducts.Rows[rowIndex].Cells[2].Value.ToString());
                decimal ProductTotal = decimal.Parse(dgvAddedProducts.Rows[rowIndex].Cells[3].Value.ToString());
                decimal OldSubTotal = decimal.Parse(txtSubTotal.Text);
                //Delete the product and display the new table
                transactionDT.Rows[rowIndex].Delete();
                dgvAddedProducts.DataSource = transactionDT;
                //Display the subtotal after delete the product
                decimal NewSubTotal = OldSubTotal - ProductTotal;
                txtSubTotal.Text = NewSubTotal.ToString();
                txtProductsearch.Text = ProductName;
                txtNameProduct.Text = ProductName;
                txtRate.Text = ProductRate;
                txtInventory.Text = ProductInventory;
                txtQuantity.Text = ProductQty.ToString();
            }
        }

        private void btnDiscount_Click_1(object sender, EventArgs e)
        {
            string value = txtDiscount.Text;
            if (value == "")
            {
                MessageBox.Show("Enter the discount first. Try Again");
            }
            else
            {
                //Get the discount in decimal value
                decimal previousGT = decimal.Parse(txtGrandTotal.Text);
                decimal discount = decimal.Parse(txtDiscount.Text);
                //Calculate the grand total based on this count
                decimal grandTotal = ((100 - discount) / 100) * previousGT;
                //Display the grandtotal in textbox
                txtGrandTotal.Text = grandTotal.ToString();
            }
        }

        private void txtProductsearch_TextChanged_1(object sender, EventArgs e)
        {
            //Get the keyword from product search combobox
            string keyword = txtProductsearch.Text;
            //Check if we have value on cmbsearchproduct or not
            if (keyword == "")
            {
                txtNameProduct.Text = "";
                txtInventory.Text = "";
                txtRate.Text = "";
                txtQuantity.Text = "";
                return;
            }
            //Search the products and display on respective textboxes
            productsBLL p = pDAL.GetProductsForTransaction(keyword);
            //Set the values on textboxes based on p object
            txtNameProduct.Text = p.name;
            txtInventory.Text = p.qty.ToString();
            txtRate.Text = p.price.ToString();
        }
    }
}
