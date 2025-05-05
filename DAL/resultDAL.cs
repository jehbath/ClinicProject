using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;
using ClinicProject2.BLL;

namespace ClinicProject2.DAL
{
    internal class resultDAL
    {
        //Create a connection string variable
        static string myconnstrng = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        #region Insert result method
        public bool insertResult(resultBLL r, out int resultID)
        {
            bool isSuccess = false;
            //Set the out transactionID to -1
            resultID = -1;
            //Create sql connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                //Writing the sql query to insert result
                string sql = "INSERT INTO result (dea_cust_id,dea_cust_name,result_type, other_investigation, date,added_by) VALUES (@dea_cust_id,@dea_cust_name,@result_type, @other_investigation,@date,@added_by); SELECT SCOPE_IDENTITY();";
                //sql command to pass the value into sql query
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Passing the value to sql query using parameters
                cmd.Parameters.AddWithValue("@dea_cust_id", r.dea_cust_id);
                cmd.Parameters.AddWithValue("@dea_cust_name", r.dea_cust_name);
                cmd.Parameters.AddWithValue("@result_type", r.result_type);
                cmd.Parameters.AddWithValue("@other_investigation", r.otherInvestigation);
                cmd.Parameters.AddWithValue("@date", r.date);
                cmd.Parameters.AddWithValue("@added_by", r.added_by);
                //Open database connection
                conn.Open();
                //Execute the query
                object o = cmd.ExecuteScalar();
                //If the query is executed successfully then the value of o will not be null,else it will be null
                if (o != null)
                {
                    //Query executed successfully
                    resultID = int.Parse(o.ToString());
                    isSuccess = true;
                }
                else
                {
                    //Failed to execute query
                    isSuccess = false;
                }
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
        #region select result method
        public DataTable selectResult(string resultID)
        {
            SqlConnection conn = new SqlConnection(myconnstrng);
            DataTable dt = new DataTable();
            try
            {
                string sql = "SELECT 'Malaria' AS TestSource, * FROM test_details_malaria WHERE result_id = @result_id UNION SELECT 'Urine General', * FROM test_details_urine WHERE ResultID = @result_id SELECT 'Stool General', * FROM test_details_stool WHERE result_id = @result_id";
                SqlCommand cmd = new SqlCommand(sql,conn);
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
    }
}
