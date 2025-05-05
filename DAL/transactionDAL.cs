using Billing_Management.BLL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Billing_Management.DAL
{
    internal class transactionDAL
    {
        //Create a connection string variable
        static string myconnstrng = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        #region Insert transaction method
        public bool Insert_Transaction(transactionsBLL t,out int transactionID)
        {
            //Create boolean value and return it
            bool isSuccess = false;
            //Set the out transactionID to -1
            transactionID = -1;
            //Create sql connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                //Writing the sql query to insert transaction
                string sql = "INSERT INTO tbl_transactions (type,dea_cust_id,dea_cust_name,grandTotal,transaction_date,tax,discount,added_by) VALUES (@type,@dea_cust_id,@dea_cust_name,@grandTotal,@transaction_date,@tax,@discount,@added_by); SELECT @@IDENTITY;";
                //sql command to pass the value into sql query
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Passing the value to sql query using parameters
                cmd.Parameters.AddWithValue("@type", t.type);
                cmd.Parameters.AddWithValue("@dea_cust_id", t.dea_cust_id);
                cmd.Parameters.AddWithValue("@dea_cust_name", t.dea_cust_name);
                cmd.Parameters.AddWithValue("@grandTotal", t.grandTotal);
                cmd.Parameters.AddWithValue("@transaction_date", t.transaction_date);
                cmd.Parameters.AddWithValue("@tax", t.tax);
                cmd.Parameters.AddWithValue("@discount", t.discount);
                cmd.Parameters.AddWithValue("@added_by", t.added_by);
                //Open database connection
                conn.Open();
                //Execute the query
                object o=cmd.ExecuteScalar();
                //If the query is executed successfully then the value of o will not be null,else it will be null
                if (o != null)
                {
                    //Query executed successfully
                    transactionID = int.Parse(o.ToString());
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
        #region Method to display all the transactions
        public DataTable DisplayALLTransactions()
        {
            //Create sql connection
            SqlConnection conn=new SqlConnection(myconnstrng);
            //Create datatable to hold the data from database temporarily
            DataTable dt = new DataTable();
            try
            {
                //Write the sql query to display all transactions
                string sql = "SELECT * FROM tbl_transactions";
                //sql command to execute query
                SqlCommand cmd = new SqlCommand(sql, conn);
                //adapter to hold the data
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //Open the connection
                conn.Open();
                //Passing the data to dt
                adapter.Fill(dt);
            }
            catch(Exception ex)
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
        #region Method to display transactions based on transaction type
        public DataTable DisplayTransactionByType (string type)
        {
            //Create sql connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Create datatable and return it
            DataTable dt = new DataTable();
            try
            {
                //Write the sql query based on transaction type
                string sql = "SELECT * FROM tbl_transactions WHERE type = @type";
                //sql command to execute the query
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@type", type);
                //Passing the value using adapter which is used to hold data
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //Open the connection 
                conn.Open();
                //Passing the value to dt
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
        #region Method to display transactions based on transaction number or dealer or customer id or grand total
        public DataTable DisplayTransactionByDcIDandGT (string keyword)
        {
            //sql connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Create new data table to hold the data temporarily
            DataTable dt = new DataTable();
            try
            {
                //Write the query to search by keyword
                string sql = "SELECT * FROM tbl_transactions WHERE id LIKE '%"+keyword+"%' OR dea_cust_id LIKE '%"+keyword+"%' OR grandTotal LIKE '%"+keyword+"%' OR transaction_date LIKE '%"+keyword+"%'";
                //sql command to execute the query
                SqlCommand cmd = new SqlCommand(sql, conn);
                //adapter to fill the dt
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //Open the connection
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
        #region Method to display Transactions based on id
        public DataTable DisplayTransactionsByID(int id)
        {
            //Sql Connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            DataTable dt = new DataTable();
            try
            {
                //Write the query to get data based on date
                string sql = "SELECT * FROM tbl_transactions WHERE id='"+id+"'";
                //sql command to execute the query
                SqlCommand cmd = new SqlCommand(sql, conn);
                //get the data and then passing it to dt
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //Open connection
                conn.Open();
                //Passing the values
                adapter.Fill(dt);
            }
            catch(Exception ex)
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
        #region Method to update grandtotal
        public bool UpdateGrandTotal(int TransactionID,decimal GrandTotal)
        {
            SqlConnection conn = new SqlConnection(myconnstrng);
            bool success = false;
            try
            {
                string sql = "UPDATE tbl_transactions SET grandTotal=@grandTotal WHERE id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@grandTotal", GrandTotal);
                cmd.Parameters.AddWithValue("@id",TransactionID);
                conn.Open();
                int rows=cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    success = true;
                }
                else
                {
                    success = false;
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
            return success;
        }
        #endregion
        #region Method to delete transaction
        public bool DeleteTransaction(int TransactionID)
        {
            SqlConnection conn = new SqlConnection(myconnstrng);
            bool isSuccess = false;
            try
            {
                string sql = "DELETE FROM tbl_transactions WHERE id='"+TransactionID+"'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    isSuccess = true;
                }
                else
                {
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
    }
}
