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
    internal class depositMicroscopicDAL
    {
        static string myconnstrng = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        #region Insert Deposit method
        private bool insertDeposit(testDetailDepositBLL d)
        {
            bool isSuccess = false;
            // create connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "INSERT INTO test_details_deposit_microscopic (result_id, dea_cust_id, dea_cust_name, pus_cells, rbcs, epith_cells, cast, ova,crystals,casts,worms,others, date, added_by) VALUES (@result_id, @dea_cust_id, @dea_cust_name, @pus_cells, @rbcs, @epith_cells, @cast, @ova,@crystals,@casts,@worms,@others, @date, @added_by)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@result_id", d.result_id);
                cmd.Parameters.AddWithValue("@dea_cust_id", d.dea_cust_id);
                cmd.Parameters.AddWithValue("@dea_cust_name", d.dea_cust_name);
                cmd.Parameters.AddWithValue("@pus_cells", d.pus_cells);
                cmd.Parameters.AddWithValue("@rbcs", d.rbcs);
                cmd.Parameters.AddWithValue("@epith_cells", d.epith_cells);
                cmd.Parameters.AddWithValue("@cast", d.cast);
                cmd.Parameters.AddWithValue("@ova", d.ova);
                cmd.Parameters.AddWithValue("@crystals", d.crystals);
                cmd.Parameters.AddWithValue("@casts", d.casts);
                cmd.Parameters.AddWithValue("@worms", d.worms);
                cmd.Parameters.AddWithValue("@others", d.others);
                cmd.Parameters.AddWithValue("@date", d.date);
                cmd.Parameters.AddWithValue("@added_by", d.added_by);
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
        private bool insertMicroscopic(testDetailDepositBLL d)
        {
            bool isSuccess = false;
            // create connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "INSERT INTO test_details_deposit_microscopic (result_id, dea_cust_id, dea_cust_name, pus_cells, rbcs, epith_cells, cast, ova,crystals,casts,worms,others, date, added_by) VALUES (@result_id, @dea_cust_id, @dea_cust_name, @pus_cells, @rbcs, @epith_cells, @cast, @ova,@crystals,@casts,@worms,@others, @date, @added_by)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@result_id", d.result_id);
                cmd.Parameters.AddWithValue("@dea_cust_id", d.dea_cust_id);
                cmd.Parameters.AddWithValue("@dea_cust_name", d.dea_cust_name);
                cmd.Parameters.AddWithValue("@pus_cells", d.pus_cells);
                cmd.Parameters.AddWithValue("@rbcs", d.rbcs);
                cmd.Parameters.AddWithValue("@epith_cells", d.epith_cells);
                cmd.Parameters.AddWithValue("@cast", d.cast);
                cmd.Parameters.AddWithValue("@ova", d.ova);
                cmd.Parameters.AddWithValue("@crystals", d.crystals);
                cmd.Parameters.AddWithValue("@casts", d.casts);
                cmd.Parameters.AddWithValue("@worms", d.worms);
                cmd.Parameters.AddWithValue("@others", d.others);
                cmd.Parameters.AddWithValue("@date", d.date);
                cmd.Parameters.AddWithValue("@added_by", d.added_by);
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
