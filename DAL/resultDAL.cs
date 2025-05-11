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
        public DataTable selectResult(int resultID)
        {
            SqlConnection conn = new SqlConnection(myconnstrng);
            DataTable dt = new DataTable();
            try
            {
                string sql = "SELECT * FROM result WHERE id = @result_id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@result_id", resultID);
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
        #region select test method
        public DataTable selectTest(string selected, int resultID)
        {
            SqlConnection conn = new SqlConnection(myconnstrng);
            DataTable dt = new DataTable();
            try
            {
                switch (selected)
                {
                    case "Malaria":
                        string sql = "SELECT * FROM test_details_malaria WHERE result_id = @result_id";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@result_id", resultID);
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        conn.Open();
                        adapter.Fill(dt);
                        break;
                    case "Urine General":
                        sql = "SELECT * FROM test_details_urine WHERE result_id = @result_id";
                        cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@result_id", resultID);
                        adapter = new SqlDataAdapter(cmd);
                        conn.Open();
                        adapter.Fill(dt);
                        break;
                    case "Stool General":
                        sql = "SELECT * FROM test_details_stool WHERE result_id = @result_id";
                        cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@result_id", resultID);
                        adapter = new SqlDataAdapter(cmd);
                        conn.Open();
                        adapter.Fill(dt);
                        break;
                    case "Deposit Examination":
                        sql = "SELECT * FROM test_details_deposit WHERE result_id = @result_id";
                        cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@result_id", resultID);
                        adapter = new SqlDataAdapter(cmd);
                        conn.Open();
                        adapter.Fill(dt);
                        break;
                    case "Microscopic Examination":
                        sql = "SELECT * FROM test_details_microscopic WHERE result_id = @result_id";
                        cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@result_id", resultID);
                        adapter = new SqlDataAdapter(cmd);
                        conn.Open();
                        adapter.Fill(dt);
                        break;
                    case "Widal Test for Enterica":
                        sql = "SELECT * FROM test_details_enterica WHERE result_id = @result_id";
                        cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@result_id", resultID);
                        adapter = new SqlDataAdapter(cmd);
                        conn.Open();
                        adapter.Fill(dt);
                        break;
                    case "Widal Test for Brucella":
                        sql = "SELECT * FROM test_details_brucella WHERE result_id = @result_id";
                        cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@result_id", resultID);
                        adapter = new SqlDataAdapter(cmd);
                        conn.Open();
                        adapter.Fill(dt);
                        break;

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
            return dt;
        }
        #endregion
    }
}
