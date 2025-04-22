using Billing_Management.BLL;
using Billing_Management.DAL;
using System;
using System.Data;
using System.Windows.Forms;

namespace Billing_Management.UI
{
    public partial class frmEditTransaction : Form
    {
        public frmEditTransaction()
        {
            InitializeComponent();
        }
        transactionDAL tdal = new transactionDAL();
        transactionDetailDAL tdDAL = new transactionDetailDAL();
        productsDAL pdal = new productsDAL();
        decimal PreviousQty;
        decimal ReturnAmount;
        decimal SumReturnAmount = 0;

        private void lblTop_Click(object sender, EventArgs e)
        {

        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvTransactionDetails_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void dgvTransactionDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void Clear()
        {
            txtID.Text = "";
            txtName.Text = "";
            txtQty.Text = "";
            txtRate.Text = "";
        }

        private bool DeleteTransaction(string Pname, decimal Pqty, decimal Prate, int Tid, out decimal ReturnAmount)
        {
            string ProductName = Pname;
            productsBLL p = pdal.GetproductIDfromname(ProductName);
            decimal ProductQty = Pqty;
            decimal ProductRate = Prate;
            decimal ProductTotal = ProductQty * ProductRate;
            ReturnAmount = ProductTotal;
            int TransactionID = int.Parse(dgvTransaction.Rows[0].Cells[0].Value.ToString());
            int TransactionDetailID = Tid;
            string TransactionType = dgvTransaction.Rows[0].Cells[1].Value.ToString();
            decimal TransactionGrandTotal = decimal.Parse(dgvTransaction.Rows[0].Cells[4].Value.ToString());
            bool x = false;
            bool y = false;
            bool z = false;
            if (TransactionType == "Purchase")
            {
                x = pdal.DecreaseProduct(p.id, ProductQty);
            }
            else if (TransactionType == "Sales")
            {
                x = pdal.IncreaseProduct(p.id, ProductQty);
            }
            if (dgvTransactionDetails.Rows.Count == 2)
            {
                y = tdDAL.DeleteTD(TransactionDetailID);
                z = tdal.DeleteTransaction(TransactionID);
            }
            else
            {
                decimal NewGrandTotal = TransactionGrandTotal - ProductTotal;
                y = tdal.UpdateGrandTotal(TransactionID, NewGrandTotal);
                z = tdDAL.DeleteTD(TransactionDetailID);
            }
            bool isSuccess = x & y & z;
            return isSuccess;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void dgvTransaction_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void frmEditTransaction_Load(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            SumReturnAmount = 0;
            txtReturn.Text = "";
            if (txtSearch.Text == "")
            {
                //Do nothing
            }
            else
            {
                string TextCheck = txtSearch.Text;
                bool a = char.IsDigit(TextCheck, 0);
                if (a == true)
                {
                    //Get the transaction number from the form
                    int transaction_number = int.Parse(txtSearch.Text);
                    DataTable dt1 = tdal.DisplayTransactionsByID(transaction_number);
                    DataTable dt2 = tdDAL.DisplayTransactionBasedOnID(transaction_number);
                    dgvTransaction.DataSource = dt1;
                    dgvTransactionDetails.DataSource = dt2;
                }
                else
                {
                    MessageBox.Show("Enter a number then try again.");
                    txtSearch.Text = "";
                }
            }
        }

        private void dgvTransactionDetails_RowHeaderMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            //Get the index of the item 
            int RowIndex = e.RowIndex;
            //Fill the textboxes with data
            string CheckSelected = dgvTransactionDetails.Rows[RowIndex].Cells[0].Value.ToString();
            if (CheckSelected == "")
            {
                MessageBox.Show("there is no product to edit !");
            }
            else
            {
                string Message = "Do you want to delete the product ?";
                string Title = "Edit product";
                MessageBoxButtons Buttons = MessageBoxButtons.YesNo;
                DialogResult Result = MessageBox.Show(Message, Title, Buttons, MessageBoxIcon.Question);
                if (Result == DialogResult.Yes)
                {
                    string ProductName = dgvTransactionDetails.Rows[RowIndex].Cells[1].Value.ToString();
                    decimal ProductQty = decimal.Parse(dgvTransactionDetails.Rows[RowIndex].Cells[3].Value.ToString());
                    decimal ProductRate = decimal.Parse(dgvTransactionDetails.Rows[RowIndex].Cells[2].Value.ToString());
                    int TransactionDetailID = int.Parse(dgvTransactionDetails.Rows[RowIndex].Cells[0].Value.ToString());
                    int TransactionID = int.Parse(dgvTransaction.Rows[0].Cells[0].Value.ToString());
                    bool success = DeleteTransaction(ProductName, ProductQty, ProductRate, TransactionDetailID, out ReturnAmount);
                    SumReturnAmount = SumReturnAmount + ReturnAmount;
                    if (success)
                    {
                        MessageBox.Show("The product has been deleted successfully.");
                        DataTable dt1 = tdal.DisplayTransactionsByID(TransactionID);
                        DataTable dt2 = tdDAL.DisplayTransactionBasedOnID(TransactionID);
                        dgvTransaction.DataSource = dt1;
                        dgvTransactionDetails.DataSource = dt2;
                        Clear();
                        txtReturn.Text = SumReturnAmount.ToString();
                    }
                    else
                    {
                        MessageBox.Show("The product has not been deleted.");
                    }
                }
                else
                {
                    txtID.Text = dgvTransactionDetails.Rows[RowIndex].Cells[0].Value.ToString();
                    txtName.Text = dgvTransactionDetails.Rows[RowIndex].Cells[1].Value.ToString();
                    txtRate.Text = dgvTransactionDetails.Rows[RowIndex].Cells[2].Value.ToString();
                    txtQty.Text = dgvTransactionDetails.Rows[RowIndex].Cells[3].Value.ToString();
                    PreviousQty = decimal.Parse(dgvTransactionDetails.Rows[RowIndex].Cells[3].Value.ToString());
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            string CheckProductSelected = txtID.Text;
            if (CheckProductSelected == "")
            {
                MessageBox.Show("Select the product you want to edit first.");
            }
            else
            {
                string ProductName = txtName.Text;
                productsBLL p = pdal.GetproductIDfromname(ProductName);
                decimal Qty = decimal.Parse(txtQty.Text);
                decimal ProductRate = decimal.Parse(txtRate.Text);
                decimal Total = Qty * ProductRate;
                int TransactionID = int.Parse(dgvTransaction.Rows[0].Cells[0].Value.ToString());
                if (Qty < 0 || Qty == 0)
                {
                    MessageBox.Show("Enter a valid Quantity.");
                }
                else if (Qty < PreviousQty)
                {
                    string TransactionType = dgvTransaction.Rows[0].Cells[1].Value.ToString();
                    decimal TransactionGrandTotal = decimal.Parse(dgvTransaction.Rows[0].Cells[4].Value.ToString());
                    bool x = false;
                    if (TransactionType == "Purchase")
                    {
                        x = pdal.DecreaseProduct(p.id, Qty);
                    }
                    else if (TransactionType == "Sales")
                    {
                        x = pdal.IncreaseProduct(p.id, Qty);
                    }
                    decimal NewQty = PreviousQty - Qty;
                    decimal NewTotal = NewQty * ProductRate;
                    int TDid = int.Parse(CheckProductSelected);
                    bool y = tdDAL.UpdateQtyandTotal(NewQty, NewTotal, TDid);
                    decimal NewGrandTotal = TransactionGrandTotal - Total;
                    bool z = tdal.UpdateGrandTotal(TransactionID, NewGrandTotal);
                    bool success = x & y & z;
                    SumReturnAmount = SumReturnAmount + Total;
                    if (success)
                    {
                        MessageBox.Show("the product has been edited successfully.");
                        DataTable dt1 = tdal.DisplayTransactionsByID(TransactionID);
                        DataTable dt2 = tdDAL.DisplayTransactionBasedOnID(TransactionID);
                        dgvTransaction.DataSource = dt1;
                        dgvTransactionDetails.DataSource = dt2;
                        Clear();
                        txtReturn.Text = SumReturnAmount.ToString();
                    }
                    else
                    {
                        MessageBox.Show("the product has not been edited.");
                    }
                }
                else if (Qty == PreviousQty)
                {
                    int Tid = int.Parse(CheckProductSelected);
                    bool success = DeleteTransaction(ProductName, Qty, ProductRate, Tid, out ReturnAmount);
                    SumReturnAmount = SumReturnAmount + ReturnAmount;
                    if (success)
                    {
                        MessageBox.Show("The product has been deleted successfully.");
                        DataTable dt1 = tdal.DisplayTransactionsByID(TransactionID);
                        DataTable dt2 = tdDAL.DisplayTransactionBasedOnID(TransactionID);
                        dgvTransaction.DataSource = dt1;
                        dgvTransactionDetails.DataSource = dt2;
                        Clear();
                        txtReturn.Text = SumReturnAmount.ToString();
                    }
                    else
                    {
                        MessageBox.Show("The product has not been deleted.");
                    }
                }
                else
                {
                    MessageBox.Show("If you want to add more product, print a new invoice.");
                }
            }
        }

        private void dgvTransaction_RowHeaderMouseClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            int RowIndex = e.RowIndex;
            string CheckSelected = dgvTransaction.Rows[RowIndex].Cells[0].Value.ToString();
            if (CheckSelected == "")
            {
                MessageBox.Show("there is no transaction to delete !");
            }
            else
            {
                string Message = "Are you sure you want to delete all the product in the invoice ?";
                string Title = "Delete an invoice";
                MessageBoxButtons Buttons = MessageBoxButtons.YesNo;
                DialogResult Result = MessageBox.Show(Message, Title, Buttons, MessageBoxIcon.Warning);
                bool x = false;
                bool y = false;
                if (Result == DialogResult.Yes)
                {
                    int NumberOfRows = dgvTransactionDetails.Rows.Count;
                    int TransactionID = int.Parse(dgvTransaction.Rows[0].Cells[0].Value.ToString());
                    decimal Total = decimal.Parse(dgvTransaction.Rows[0].Cells[3].Value.ToString());
                    for (int i = 0; (i < NumberOfRows - 1); i++)
                    {
                        decimal Qty = decimal.Parse(dgvTransactionDetails.Rows[i].Cells[3].Value.ToString());
                        string ProductName = dgvTransactionDetails.Rows[i].Cells[1].Value.ToString();
                        productsBLL p = pdal.GetproductIDfromname(ProductName);
                        string TransactionType = dgvTransaction.Rows[0].Cells[1].Value.ToString();
                        int TDid = int.Parse(dgvTransactionDetails.Rows[i].Cells[0].Value.ToString());
                        if (TransactionType == "Purchase")
                        {
                            x = pdal.DecreaseProduct(p.id, Qty);
                        }
                        else if (TransactionType == "Sales")
                        {
                            x = pdal.IncreaseProduct(p.id, Qty);
                        }
                        y = tdDAL.DeleteTD(TDid);
                    }
                    bool z = tdal.DeleteTransaction(TransactionID);
                    SumReturnAmount = SumReturnAmount + Total;
                    bool success = x & y & z;
                    if (success)
                    {
                        MessageBox.Show("The invoice has been deleted Successfully.");
                        dgvTransaction.DataSource = null;
                        dgvTransactionDetails.DataSource = null;
                        Clear();
                        txtReturn.Text = SumReturnAmount.ToString();
                    }
                    else
                    {
                        MessageBox.Show("The invoice has not been deleted.");
                    }
                }
                else
                {
                    //Do nothing
                }
            }
        }
    }
}
