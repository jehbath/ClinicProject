using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicProject2.BLL;

namespace ClinicProject2.DAL
{
    internal class entericaBrucellaDAL
    {
        static string myconnstrng = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        #region Insert Deposit method
        private bool insertEnterica(testDetailEntericaBLL e)
        {
            bool isSuccess = false;
            // create connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "INSERT INTO test_details_deposit_microscopic (result_id, dea_cust_id, dea_cust_name, s_typhi_O, s_typhi_BO, titer, date, added_by) VALUES (@result_id, @dea_cust_id, @dea_cust_name, @s_typhi_O, @s_typhi_BO, @titer, @date, @added_by)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@result_id", e.result_id);
                cmd.Parameters.AddWithValue("@dea_cust_id", e.dea_cust_id);
                cmd.Parameters.AddWithValue("@dea_cust_name", e.dea_cust_name);
                cmd.Parameters.AddWithValue("@s_typhi_O", e.s_typhi_O);
                cmd.Parameters.AddWithValue("@s_typhi_BO", e.s_typhi_BO);
                cmd.Parameters.AddWithValue("@titer", e.titer);
                cmd.Parameters.AddWithValue("@date", e.date);
                cmd.Parameters.AddWithValue("@added_by", e.added_by);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                    isSuccess = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return isSuccess;
        }
        #endregion
        #region Insert Microscopic method
        private bool insertMicroscopic(testDetailEntericaBLL m)
        {
            bool isSuccess = false;
            // create connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "INSERT INTO test_details_deposit_microscopic (result_id, dea_cust_id, dea_cust_name, s_typhi_O, s_typhi_BO, titer, date, added_by) VALUES (@result_id, @dea_cust_id, @dea_cust_name, @s_typhi_O, @s_typhi_BO, @titer, @date, @added_by)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@result_id", m.result_id);
                cmd.Parameters.AddWithValue("@dea_cust_id", m.dea_cust_id);
                cmd.Parameters.AddWithValue("@dea_cust_name", m.dea_cust_name);
                cmd.Parameters.AddWithValue("@s_typhi_O", m.s_typhi_O);
                cmd.Parameters.AddWithValue("@s_typhi_BO", m.s_typhi_BO);
                cmd.Parameters.AddWithValue("@titer", m.titer);
                cmd.Parameters.AddWithValue("@date", m.date);
                cmd.Parameters.AddWithValue("@added_by", m.added_by);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                    isSuccess = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return isSuccess;
        }
        #endregion

    }
}
