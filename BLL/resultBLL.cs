using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicProject2.BLL
{
    internal class resultBLL
    {
        public int id { get; set; }
        public int dea_cust_id { get; set; }
        public string dea_cust_name { get; set; }
        public string result_type { get; set; }
        public string otherInvestigation { get; set; }
        public string date { get; set; }
        public int added_by { get; set; }
    }
}
