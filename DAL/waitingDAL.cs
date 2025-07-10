using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicProject2.DAL
{
    internal class waitingDAL
    {
        //Create a connection string variable
        static string myconnstrng = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        #region select waiting method
        public DataTable waitingNumber(DateTime date)
        {
            DataTable dt = new DataTable();
            SqlConnection conn = new SqlConnection(myconnstrng);
            string sql = "SELECT waiting_number FROM waiting WHERE CAST(date AS DATE) = @date";
            try
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@date", date);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                conn.Open();
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return dt;
        }
        #endregion
        #region Insert waiting method
        public bool InsertWaitingNumber(int waitingNumber)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);
            string sql = "INSERT INTO waiting (date, waiting_number) VALUES (@date, @waiting_number)";
            try
            {
                DateTime date = DateTime.Today;
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@waiting_number", waitingNumber);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                isSuccess = rows > 0;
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
        #region update waiting number method
        public bool updateWaitingNumber(int waitingNumber, DateTime date)
        {
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);
            string sql = "UPDATE waiting SET waiting_number = @waiting_number WHERE CAST(date AS DATE) = @date";
            try
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@waiting_number", waitingNumber);
                cmd.Parameters.AddWithValue("@date", date);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                isSuccess = rows > 0;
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
