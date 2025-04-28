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
    internal class urineStoolDAL
    {
        static string myconnstrng = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        #region Insert Urine method
        private bool insertUrine (testDetailsUrineBLL u)
        {
            bool isSuccess = false;
            // create connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "INSERT INTO test_details_urine (result_id, dea_cust_id, dea_cust_name, color, reaction, albumin, sugar, acetone, protien, bile_pigments, date, added_by) VALUES (@result_id, @dea_cust_id, @dea_cust_name, @color, @reaction, @albumin, @sugar, @acetone, @protien, @bile_pigments, @date, @added_by)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@result_id", u.result_id);
                cmd.Parameters.AddWithValue("@dea_cust_id", u.dea_cust_id);
                cmd.Parameters.AddWithValue("@dea_cust_name", u.dea_cust_name);
                cmd.Parameters.AddWithValue("@color", u.color);
                cmd.Parameters.AddWithValue("@reaction", u.reaction);
                cmd.Parameters.AddWithValue("@albumin", u.albumin);
                cmd.Parameters.AddWithValue("@sugar", u.sugar);
                cmd.Parameters.AddWithValue("@acetone", u.acetone);
                cmd.Parameters.AddWithValue("@protien", u.protien);
                cmd.Parameters.AddWithValue("@bile_pigments", u.bile_pigments);
                cmd.Parameters.AddWithValue("@date", u.date);
                cmd.Parameters.AddWithValue("@added_by", u.added_by);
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
        #region Insert Stool method
        private bool insertStool (testDetailsUrineBLL s)
        {
            bool isSuccess = false;
            // create connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "INSERT INTO test_details_stool (result_id, dea_cust_id, dea_cust_name, color, reaction, albumin, sugar, acetone, protien, bile_pigments, date, added_by) VALUES (@result_id, @dea_cust_id, @dea_cust_name, @color, @reaction, @albumin, @sugar, @acetone, @protien, @bile_pigments, @date, @added_by)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@result_id", s.result_id);
                cmd.Parameters.AddWithValue("@dea_cust_id", s.dea_cust_id);
                cmd.Parameters.AddWithValue("@dea_cust_name", s.dea_cust_name);
                cmd.Parameters.AddWithValue("@color", s.color);
                cmd.Parameters.AddWithValue("@reaction", s.reaction);
                cmd.Parameters.AddWithValue("@albumin", s.albumin);
                cmd.Parameters.AddWithValue("@sugar", s.sugar);
                cmd.Parameters.AddWithValue("@acetone", s.acetone);
                cmd.Parameters.AddWithValue("@protien", s.protien);
                cmd.Parameters.AddWithValue("@bile_pigments", s.bile_pigments);
                cmd.Parameters.AddWithValue("@date", s.date);
                cmd.Parameters.AddWithValue("@added_by", s.added_by);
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
