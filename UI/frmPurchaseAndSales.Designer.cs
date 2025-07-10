using System.Drawing;
using System.Windows.Forms;

namespace Billing_Management.UI
{
    partial class frmPurchaseAndSales
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnl_container = new System.Windows.Forms.Panel();
            this.lblCalculationTitle = new System.Windows.Forms.Label();
            this.lblProductTitle = new System.Windows.Forms.Label();
            this.lblDGVTitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlCalculation = new System.Windows.Forms.Panel();
            this.btnVat = new System.Windows.Forms.Button();
            this.btnDiscount = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtPaidAmount = new System.Windows.Forms.TextBox();
            this.txtGrandTotal = new System.Windows.Forms.TextBox();
            this.txtReturnAmount = new System.Windows.Forms.TextBox();
            this.txtVat = new System.Windows.Forms.TextBox();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.txtSubTotal = new System.Windows.Forms.TextBox();
            this.lblReturnAmount = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblVat = new System.Windows.Forms.Label();
            this.lblGrandTotal = new System.Windows.Forms.Label();
            this.lblPaidAmount = new System.Windows.Forms.Label();
            this.lblSubTotal = new System.Windows.Forms.Label();
            this.pnlDataGridView = new System.Windows.Forms.Panel();
            this.dgvAddedProducts = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtProductsearch = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtNameProduct = new System.Windows.Forms.TextBox();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.txtRate = new System.Windows.Forms.TextBox();
            this.txtInventory = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.lblInventory = new System.Windows.Forms.Label();
            this.lblRate = new System.Windows.Forms.Label();
            this.lblProductSearch = new System.Windows.Forms.Label();
            this.pnlDeaCust = new System.Windows.Forms.Panel();
            this.lblDeaCust = new System.Windows.Forms.Label();
            this.dtpBillDate = new System.Windows.Forms.DateTimePicker();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblBillDate = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnl_container.SuspendLayout();
            this.pnlCalculation.SuspendLayout();
            this.pnlDataGridView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAddedProducts)).BeginInit();
            this.panel2.SuspendLayout();
            this.pnlDeaCust.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_container
            // 
            this.pnl_container.Controls.Add(this.lblCalculationTitle);
            this.pnl_container.Controls.Add(this.lblProductTitle);
            this.pnl_container.Controls.Add(this.lblDGVTitle);
            this.pnl_container.Controls.Add(this.panel1);
            this.pnl_container.Controls.Add(this.pnlCalculation);
            this.pnl_container.Controls.Add(this.pnlDataGridView);
            this.pnl_container.Controls.Add(this.panel2);
            this.pnl_container.Controls.Add(this.pnlDeaCust);
            this.pnl_container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_container.Location = new System.Drawing.Point(0, 0);
            this.pnl_container.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_container.Name = "pnl_container";
            this.pnl_container.Size = new System.Drawing.Size(1230, 626);
            this.pnl_container.TabIndex = 0;
            this.pnl_container.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_container_Paint);
            // 
            // lblCalculationTitle
            // 
            this.lblCalculationTitle.AutoSize = true;
            this.lblCalculationTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCalculationTitle.Location = new System.Drawing.Point(1112, 239);
            this.lblCalculationTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalculationTitle.Name = "lblCalculationTitle";
            this.lblCalculationTitle.Size = new System.Drawing.Size(111, 23);
            this.lblCalculationTitle.TabIndex = 0;
            this.lblCalculationTitle.Text = "بيانات الحساب";
            // 
            // lblProductTitle
            // 
            this.lblProductTitle.AutoSize = true;
            this.lblProductTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblProductTitle.Location = new System.Drawing.Point(1129, 155);
            this.lblProductTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProductTitle.Name = "lblProductTitle";
            this.lblProductTitle.Size = new System.Drawing.Size(91, 23);
            this.lblProductTitle.TabIndex = 0;
            this.lblProductTitle.Text = "بيانات الفئة";
            // 
            // lblDGVTitle
            // 
            this.lblDGVTitle.AutoSize = true;
            this.lblDGVTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDGVTitle.Location = new System.Drawing.Point(10, 240);
            this.lblDGVTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDGVTitle.Name = "lblDGVTitle";
            this.lblDGVTitle.Size = new System.Drawing.Size(119, 23);
            this.lblDGVTitle.TabIndex = 0;
            this.lblDGVTitle.Text = "الفئات المضافة";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkCyan;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1230, 36);
            this.panel1.TabIndex = 83;
            // 
            // pnlCalculation
            // 
            this.pnlCalculation.Controls.Add(this.btnVat);
            this.pnlCalculation.Controls.Add(this.btnDiscount);
            this.pnlCalculation.Controls.Add(this.btnSave);
            this.pnlCalculation.Controls.Add(this.txtPaidAmount);
            this.pnlCalculation.Controls.Add(this.txtGrandTotal);
            this.pnlCalculation.Controls.Add(this.txtReturnAmount);
            this.pnlCalculation.Controls.Add(this.txtVat);
            this.pnlCalculation.Controls.Add(this.txtDiscount);
            this.pnlCalculation.Controls.Add(this.txtSubTotal);
            this.pnlCalculation.Controls.Add(this.lblReturnAmount);
            this.pnlCalculation.Controls.Add(this.lblDiscount);
            this.pnlCalculation.Controls.Add(this.lblVat);
            this.pnlCalculation.Controls.Add(this.lblGrandTotal);
            this.pnlCalculation.Controls.Add(this.lblPaidAmount);
            this.pnlCalculation.Controls.Add(this.lblSubTotal);
            this.pnlCalculation.Location = new System.Drawing.Point(620, 252);
            this.pnlCalculation.Margin = new System.Windows.Forms.Padding(4);
            this.pnlCalculation.Name = "pnlCalculation";
            this.pnlCalculation.Size = new System.Drawing.Size(594, 359);
            this.pnlCalculation.TabIndex = 11;
            // 
            // btnVat
            // 
            this.btnVat.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.btnVat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVat.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnVat.ForeColor = System.Drawing.Color.White;
            this.btnVat.Location = new System.Drawing.Point(20, 123);
            this.btnVat.Margin = new System.Windows.Forms.Padding(4);
            this.btnVat.Name = "btnVat";
            this.btnVat.Size = new System.Drawing.Size(80, 33);
            this.btnVat.TabIndex = 32;
            this.btnVat.Text = "حساب";
            this.btnVat.UseVisualStyleBackColor = false;
            this.btnVat.Click += new System.EventHandler(this.btnVat_Click_1);
            // 
            // btnDiscount
            // 
            this.btnDiscount.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.btnDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDiscount.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btnDiscount.ForeColor = System.Drawing.Color.White;
            this.btnDiscount.Location = new System.Drawing.Point(19, 80);
            this.btnDiscount.Margin = new System.Windows.Forms.Padding(4);
            this.btnDiscount.Name = "btnDiscount";
            this.btnDiscount.Size = new System.Drawing.Size(80, 33);
            this.btnDiscount.TabIndex = 31;
            this.btnDiscount.Text = "حساب";
            this.btnDiscount.UseVisualStyleBackColor = false;
            this.btnDiscount.Click += new System.EventHandler(this.btnDiscount_Click_1);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.DarkGreen;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(288, 304);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 44);
            this.btnSave.TabIndex = 29;
            this.btnSave.Text = "حفظ";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click_1);
            // 
            // txtPaidAmount
            // 
            this.txtPaidAmount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtPaidAmount.Location = new System.Drawing.Point(106, 210);
            this.txtPaidAmount.Margin = new System.Windows.Forms.Padding(4);
            this.txtPaidAmount.Name = "txtPaidAmount";
            this.txtPaidAmount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPaidAmount.Size = new System.Drawing.Size(364, 29);
            this.txtPaidAmount.TabIndex = 13;
            this.txtPaidAmount.TextChanged += new System.EventHandler(this.txtPaidAmount_TextChanged_1);
            // 
            // txtGrandTotal
            // 
            this.txtGrandTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtGrandTotal.Location = new System.Drawing.Point(106, 167);
            this.txtGrandTotal.Margin = new System.Windows.Forms.Padding(4);
            this.txtGrandTotal.Name = "txtGrandTotal";
            this.txtGrandTotal.ReadOnly = true;
            this.txtGrandTotal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtGrandTotal.Size = new System.Drawing.Size(354, 29);
            this.txtGrandTotal.TabIndex = 12;
            // 
            // txtReturnAmount
            // 
            this.txtReturnAmount.BackColor = System.Drawing.SystemColors.Control;
            this.txtReturnAmount.Font = new System.Drawing.Font("Segoe UI", 21F);
            this.txtReturnAmount.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtReturnAmount.Location = new System.Drawing.Point(106, 244);
            this.txtReturnAmount.Margin = new System.Windows.Forms.Padding(4);
            this.txtReturnAmount.Name = "txtReturnAmount";
            this.txtReturnAmount.ReadOnly = true;
            this.txtReturnAmount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtReturnAmount.Size = new System.Drawing.Size(364, 54);
            this.txtReturnAmount.TabIndex = 11;
            this.txtReturnAmount.TextChanged += new System.EventHandler(this.txtReturnAmount_TextChanged_1);
            // 
            // txtVat
            // 
            this.txtVat.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtVat.Location = new System.Drawing.Point(106, 124);
            this.txtVat.Margin = new System.Windows.Forms.Padding(4);
            this.txtVat.Name = "txtVat";
            this.txtVat.ReadOnly = true;
            this.txtVat.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtVat.Size = new System.Drawing.Size(333, 29);
            this.txtVat.TabIndex = 10;
            this.txtVat.Text = "0";
            // 
            // txtDiscount
            // 
            this.txtDiscount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtDiscount.Location = new System.Drawing.Point(106, 81);
            this.txtDiscount.Margin = new System.Windows.Forms.Padding(4);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.ReadOnly = true;
            this.txtDiscount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtDiscount.Size = new System.Drawing.Size(381, 29);
            this.txtDiscount.TabIndex = 9;
            this.txtDiscount.Text = "0";
            // 
            // txtSubTotal
            // 
            this.txtSubTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtSubTotal.Location = new System.Drawing.Point(70, 39);
            this.txtSubTotal.Margin = new System.Windows.Forms.Padding(4);
            this.txtSubTotal.Name = "txtSubTotal";
            this.txtSubTotal.ReadOnly = true;
            this.txtSubTotal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtSubTotal.Size = new System.Drawing.Size(439, 29);
            this.txtSubTotal.TabIndex = 8;
            this.txtSubTotal.Text = "0";
            this.txtSubTotal.TextChanged += new System.EventHandler(this.txtSubTotal_TextChanged_1);
            // 
            // lblReturnAmount
            // 
            this.lblReturnAmount.AutoSize = true;
            this.lblReturnAmount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblReturnAmount.Location = new System.Drawing.Point(526, 260);
            this.lblReturnAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblReturnAmount.Name = "lblReturnAmount";
            this.lblReturnAmount.Size = new System.Drawing.Size(53, 23);
            this.lblReturnAmount.TabIndex = 7;
            this.lblReturnAmount.Text = "الباقي";
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblDiscount.Location = new System.Drawing.Point(495, 85);
            this.lblDiscount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(86, 23);
            this.lblDiscount.TabIndex = 6;
            this.lblDiscount.Text = "(%) الخصم";
            // 
            // lblVat
            // 
            this.lblVat.AutoSize = true;
            this.lblVat.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblVat.Location = new System.Drawing.Point(441, 128);
            this.lblVat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVat.Name = "lblVat";
            this.lblVat.Size = new System.Drawing.Size(147, 23);
            this.lblVat.TabIndex = 5;
            this.lblVat.Text = "(%) القيمة المضافة";
            // 
            // lblGrandTotal
            // 
            this.lblGrandTotal.AutoSize = true;
            this.lblGrandTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblGrandTotal.Location = new System.Drawing.Point(475, 171);
            this.lblGrandTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.Size = new System.Drawing.Size(117, 23);
            this.lblGrandTotal.TabIndex = 4;
            this.lblGrandTotal.Text = "الإجمالي الكامل";
            // 
            // lblPaidAmount
            // 
            this.lblPaidAmount.AutoSize = true;
            this.lblPaidAmount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblPaidAmount.Location = new System.Drawing.Point(478, 214);
            this.lblPaidAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPaidAmount.Name = "lblPaidAmount";
            this.lblPaidAmount.Size = new System.Drawing.Size(114, 23);
            this.lblPaidAmount.TabIndex = 3;
            this.lblPaidAmount.Text = "المبلغ المدفوع";
            // 
            // lblSubTotal
            // 
            this.lblSubTotal.AutoSize = true;
            this.lblSubTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubTotal.Location = new System.Drawing.Point(512, 43);
            this.lblSubTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubTotal.Name = "lblSubTotal";
            this.lblSubTotal.Size = new System.Drawing.Size(68, 23);
            this.lblSubTotal.TabIndex = 1;
            this.lblSubTotal.Text = "الإجمالي";
            // 
            // pnlDataGridView
            // 
            this.pnlDataGridView.Controls.Add(this.dgvAddedProducts);
            this.pnlDataGridView.Location = new System.Drawing.Point(7, 252);
            this.pnlDataGridView.Margin = new System.Windows.Forms.Padding(4);
            this.pnlDataGridView.Name = "pnlDataGridView";
            this.pnlDataGridView.Size = new System.Drawing.Size(586, 350);
            this.pnlDataGridView.TabIndex = 10;
            // 
            // dgvAddedProducts
            // 
            this.dgvAddedProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAddedProducts.Location = new System.Drawing.Point(7, 21);
            this.dgvAddedProducts.Margin = new System.Windows.Forms.Padding(4);
            this.dgvAddedProducts.MultiSelect = false;
            this.dgvAddedProducts.Name = "dgvAddedProducts";
            this.dgvAddedProducts.ReadOnly = true;
            this.dgvAddedProducts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvAddedProducts.RowHeadersWidth = 51;
            this.dgvAddedProducts.RowTemplate.Height = 25;
            this.dgvAddedProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAddedProducts.Size = new System.Drawing.Size(570, 318);
            this.dgvAddedProducts.TabIndex = 1;
            this.dgvAddedProducts.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvAddedProducts_RowHeaderMouseClick_1);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.txtProductsearch);
            this.panel2.Controls.Add(this.btnAdd);
            this.panel2.Controls.Add(this.txtNameProduct);
            this.panel2.Controls.Add(this.txtQuantity);
            this.panel2.Controls.Add(this.txtRate);
            this.panel2.Controls.Add(this.txtInventory);
            this.panel2.Controls.Add(this.lblQuantity);
            this.panel2.Controls.Add(this.lblProductName);
            this.panel2.Controls.Add(this.lblInventory);
            this.panel2.Controls.Add(this.lblRate);
            this.panel2.Controls.Add(this.lblProductSearch);
            this.panel2.Location = new System.Drawing.Point(7, 167);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1206, 68);
            this.panel2.TabIndex = 9;
            // 
            // txtProductsearch
            // 
            this.txtProductsearch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtProductsearch.Location = new System.Drawing.Point(957, 26);
            this.txtProductsearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtProductsearch.Name = "txtProductsearch";
            this.txtProductsearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtProductsearch.Size = new System.Drawing.Size(195, 29);
            this.txtProductsearch.TabIndex = 29;
            this.txtProductsearch.TextChanged += new System.EventHandler(this.txtProductsearch_TextChanged_1);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(15, 17);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 43);
            this.btnAdd.TabIndex = 28;
            this.btnAdd.Text = "إضافة";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click_1);
            // 
            // txtNameProduct
            // 
            this.txtNameProduct.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtNameProduct.Location = new System.Drawing.Point(706, 26);
            this.txtNameProduct.Margin = new System.Windows.Forms.Padding(4);
            this.txtNameProduct.Name = "txtNameProduct";
            this.txtNameProduct.ReadOnly = true;
            this.txtNameProduct.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNameProduct.Size = new System.Drawing.Size(195, 29);
            this.txtNameProduct.TabIndex = 11;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtQuantity.Location = new System.Drawing.Point(100, 26);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(4);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtQuantity.Size = new System.Drawing.Size(126, 29);
            this.txtQuantity.TabIndex = 10;
            this.txtQuantity.Text = "1";
            // 
            // txtRate
            // 
            this.txtRate.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtRate.Location = new System.Drawing.Point(288, 26);
            this.txtRate.Margin = new System.Windows.Forms.Padding(4);
            this.txtRate.Name = "txtRate";
            this.txtRate.ReadOnly = true;
            this.txtRate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtRate.Size = new System.Drawing.Size(134, 29);
            this.txtRate.TabIndex = 9;
            // 
            // txtInventory
            // 
            this.txtInventory.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtInventory.Location = new System.Drawing.Point(476, 26);
            this.txtInventory.Margin = new System.Windows.Forms.Padding(4);
            this.txtInventory.Name = "txtInventory";
            this.txtInventory.ReadOnly = true;
            this.txtInventory.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtInventory.Size = new System.Drawing.Size(165, 29);
            this.txtInventory.TabIndex = 8;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblQuantity.Location = new System.Drawing.Point(233, 30);
            this.lblQuantity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(54, 23);
            this.lblQuantity.TabIndex = 6;
            this.lblQuantity.Text = "الكمية";
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblProductName.Location = new System.Drawing.Point(909, 30);
            this.lblProductName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(48, 23);
            this.lblProductName.TabIndex = 4;
            this.lblProductName.Text = "الإسم";
            // 
            // lblInventory
            // 
            this.lblInventory.AutoSize = true;
            this.lblInventory.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblInventory.Location = new System.Drawing.Point(645, 30);
            this.lblInventory.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInventory.Name = "lblInventory";
            this.lblInventory.Size = new System.Drawing.Size(66, 23);
            this.lblInventory.TabIndex = 3;
            this.lblInventory.Text = "المخزون";
            // 
            // lblRate
            // 
            this.lblRate.AutoSize = true;
            this.lblRate.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblRate.Location = new System.Drawing.Point(429, 30);
            this.lblRate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(51, 23);
            this.lblRate.TabIndex = 2;
            this.lblRate.Text = "السعر";
            // 
            // lblProductSearch
            // 
            this.lblProductSearch.AutoSize = true;
            this.lblProductSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblProductSearch.Location = new System.Drawing.Point(1160, 30);
            this.lblProductSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProductSearch.Name = "lblProductSearch";
            this.lblProductSearch.Size = new System.Drawing.Size(52, 23);
            this.lblProductSearch.TabIndex = 1;
            this.lblProductSearch.Text = "البحث";
            // 
            // pnlDeaCust
            // 
            this.pnlDeaCust.Controls.Add(this.lblDeaCust);
            this.pnlDeaCust.Controls.Add(this.dtpBillDate);
            this.pnlDeaCust.Controls.Add(this.txtName);
            this.pnlDeaCust.Controls.Add(this.txtEmail);
            this.pnlDeaCust.Controls.Add(this.txtContact);
            this.pnlDeaCust.Controls.Add(this.txtAddress);
            this.pnlDeaCust.Controls.Add(this.txtSearch);
            this.pnlDeaCust.Controls.Add(this.lblAddress);
            this.pnlDeaCust.Controls.Add(this.lblBillDate);
            this.pnlDeaCust.Controls.Add(this.lblContact);
            this.pnlDeaCust.Controls.Add(this.lblName);
            this.pnlDeaCust.Controls.Add(this.lblEmail);
            this.pnlDeaCust.Controls.Add(this.lblSearch);
            this.pnlDeaCust.Location = new System.Drawing.Point(7, 44);
            this.pnlDeaCust.Margin = new System.Windows.Forms.Padding(4);
            this.pnlDeaCust.Name = "pnlDeaCust";
            this.pnlDeaCust.Size = new System.Drawing.Size(1206, 107);
            this.pnlDeaCust.TabIndex = 8;
            // 
            // lblDeaCust
            // 
            this.lblDeaCust.AutoSize = true;
            this.lblDeaCust.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDeaCust.Location = new System.Drawing.Point(1099, -6);
            this.lblDeaCust.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDeaCust.Name = "lblDeaCust";
            this.lblDeaCust.Size = new System.Drawing.Size(114, 23);
            this.lblDeaCust.TabIndex = 0;
            this.lblDeaCust.Text = "بيانات المريض";
            // 
            // dtpBillDate
            // 
            this.dtpBillDate.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpBillDate.Location = new System.Drawing.Point(7, 53);
            this.dtpBillDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpBillDate.Name = "dtpBillDate";
            this.dtpBillDate.Size = new System.Drawing.Size(208, 29);
            this.dtpBillDate.TabIndex = 12;
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtName.Location = new System.Drawing.Point(904, 63);
            this.txtName.Margin = new System.Windows.Forms.Padding(4);
            this.txtName.Name = "txtName";
            this.txtName.ReadOnly = true;
            this.txtName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtName.Size = new System.Drawing.Size(241, 29);
            this.txtName.TabIndex = 11;
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtEmail.Location = new System.Drawing.Point(534, 17);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = true;
            this.txtEmail.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtEmail.Size = new System.Drawing.Size(256, 29);
            this.txtEmail.TabIndex = 10;
            // 
            // txtContact
            // 
            this.txtContact.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtContact.Location = new System.Drawing.Point(534, 59);
            this.txtContact.Margin = new System.Windows.Forms.Padding(4);
            this.txtContact.Name = "txtContact";
            this.txtContact.ReadOnly = true;
            this.txtContact.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtContact.Size = new System.Drawing.Size(256, 29);
            this.txtContact.TabIndex = 9;
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtAddress.Location = new System.Drawing.Point(223, 18);
            this.txtAddress.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ReadOnly = true;
            this.txtAddress.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAddress.Size = new System.Drawing.Size(242, 64);
            this.txtAddress.TabIndex = 8;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtSearch.Location = new System.Drawing.Point(904, 21);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtSearch.Size = new System.Drawing.Size(241, 29);
            this.txtSearch.TabIndex = 7;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged_2);
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblAddress.Location = new System.Drawing.Point(472, 22);
            this.lblAddress.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblAddress.Size = new System.Drawing.Size(58, 23);
            this.lblAddress.TabIndex = 6;
            this.lblAddress.Text = "الموقع";
            // 
            // lblBillDate
            // 
            this.lblBillDate.AutoSize = true;
            this.lblBillDate.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblBillDate.Location = new System.Drawing.Point(117, 21);
            this.lblBillDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBillDate.Name = "lblBillDate";
            this.lblBillDate.Size = new System.Drawing.Size(102, 23);
            this.lblBillDate.TabIndex = 5;
            this.lblBillDate.Text = "تاريخ الفاتورة";
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblContact.Location = new System.Drawing.Point(798, 66);
            this.lblContact.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblContact.Name = "lblContact";
            this.lblContact.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblContact.Size = new System.Drawing.Size(86, 23);
            this.lblContact.TabIndex = 4;
            this.lblContact.Text = "رقم الهاتف";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblName.Location = new System.Drawing.Point(1157, 63);
            this.lblName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblName.Name = "lblName";
            this.lblName.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblName.Size = new System.Drawing.Size(48, 23);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "الإسم";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblEmail.Location = new System.Drawing.Point(813, 25);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblEmail.Size = new System.Drawing.Size(57, 23);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "الإيميل";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSearch.Location = new System.Drawing.Point(1153, 25);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(52, 23);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "البحث";
            // 
            // frmPurchaseAndSales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.ClientSize = new System.Drawing.Size(1230, 626);
            this.Controls.Add(this.pnl_container);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmPurchaseAndSales";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Purchase and Sales";
            this.pnl_container.ResumeLayout(false);
            this.pnl_container.PerformLayout();
            this.pnlCalculation.ResumeLayout(false);
            this.pnlCalculation.PerformLayout();
            this.pnlDataGridView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAddedProducts)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlDeaCust.ResumeLayout(false);
            this.pnlDeaCust.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        public Panel pnl_container;
        private Panel pnlCalculation;
        private Button btnVat;
        private Button btnDiscount;
        private Button btnSave;
        private TextBox txtPaidAmount;
        private TextBox txtGrandTotal;
        private TextBox txtReturnAmount;
        private TextBox txtVat;
        private TextBox txtDiscount;
        private TextBox txtSubTotal;
        private Label lblReturnAmount;
        private Label lblDiscount;
        private Label lblVat;
        private Label lblGrandTotal;
        private Label lblPaidAmount;
        private Label lblSubTotal;
        private Label lblCalculationTitle;
        private Panel pnlDataGridView;
        private DataGridView dgvAddedProducts;
        private Label lblDGVTitle;
        private Panel panel2;
        private TextBox txtProductsearch;
        private Button btnAdd;
        private TextBox txtNameProduct;
        private TextBox txtQuantity;
        private TextBox txtRate;
        private TextBox txtInventory;
        private Label lblQuantity;
        private Label lblProductName;
        private Label lblInventory;
        private Label lblRate;
        private Label lblProductSearch;
        private Label lblProductTitle;
        private Panel pnlDeaCust;
        private DateTimePicker dtpBillDate;
        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtContact;
        private TextBox txtAddress;
        private TextBox txtSearch;
        private Label lblAddress;
        private Label lblBillDate;
        private Label lblContact;
        private Label lblName;
        private Label lblEmail;
        private Label lblSearch;
        private Label lblDeaCust;
        private Panel panel1;
    }
}