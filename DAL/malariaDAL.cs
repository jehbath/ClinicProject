using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClinicProject2.BLL;

namespace ClinicProject2.DAL
{
    internal class malariaDAL
    {
        static string connectionString = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        #region Insert Malaria method
        private bool insertMalaria(testDetailsMalariaBLL m)
        {
            bool isSuccess = false;
            // create connection
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                string sql = "INSERT INTO test_details_malaria (result_id, dea_cust_id, dea_cust_name, BFMalaria, LCTHPylori, hb, hbPercent, twbc, esr, rrs, rrsPercent, fbs, hpp, urineforHCG, serumforHCG, uricAcid, uricAcidAdd, urea, cretatinine, bloodGrouping, rh, serbatine,date ,added_by) VALUES (@result_id, @dea_cust_id, @dea_cust_name,@BFMalaria,@LCTHPylori,@hb,@hbPercent,@twbc,@esr,@rrs,@rrsPercent,@fbs,@hpp,@urineforHCG,@serumforHCG,@uricAcid,@uricAcidAdd,@urea,@cretatinine,@bloodGrouping,@rh,@serbatine,@date ,@added_by)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@result_id", m.result_id);
                cmd.Parameters.AddWithValue("@dea_cust_id", m.dea_cust_id);
                cmd.Parameters.AddWithValue("@dea_cust_name", m.dea_cust_name);
                cmd.Parameters.AddWithValue("@BFMalaria", m.BFMalaria);
                cmd.Parameters.AddWithValue("@LCTHPylori", m.LCTHPylori);
                cmd.Parameters.AddWithValue("@hb", m.hb);
                cmd.Parameters.AddWithValue("@hbPercent", m.hbPercent);
                cmd.Parameters.AddWithValue("@twbc", m.twbc);
                cmd.Parameters.AddWithValue("@esr", m.esr);
                cmd.Parameters.AddWithValue("@rrs", m.rrs);
                cmd.Parameters.AddWithValue("@rrsPercent", m.rrsPercent);
                cmd.Parameters.AddWithValue("@fbs", m.fbs);
                cmd.Parameters.AddWithValue("@hpp", m.hpp);
                cmd.Parameters.AddWithValue("@urineforHCG", m.urineforHCG);
                cmd.Parameters.AddWithValue("@serumforHCG", m.serumforHCG);
                cmd.Parameters.AddWithValue("@ur
        #endregion

    }
}
