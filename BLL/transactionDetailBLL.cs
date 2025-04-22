using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Billing_Management.BLL
{
    internal class transactionDetailBLL
    {
        public int id { get; set; }
        public int transaction_number { get; set; }
        public string product_name { get; set; }
        public decimal price { get; set; }
        public decimal qty { get; set; }
        public decimal total { get; set; }
        public int dea_cust_id { get; set; }
        public string added_date { get; set; }
        public int added_by { get; set; }
    }
}
