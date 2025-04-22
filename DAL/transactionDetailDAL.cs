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
    internal class transactionDetailDAL
    {
        //Create connection string
        static string myconnstrng = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        #region Insert method for transaction detail
        public bool InsertTransactionDetail(transactionDetailBLL td)
        {
            //Create boolean value and set its default value to false
            bool isSuccess = false;
            //Create database connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                //Writing sql query to insert
                string sql = "INSERT INTO tbl_transaction_detail (product_name,price, qty, total, dea_cust_id,transaction_number, added_date, added_by) VALUES (@product_name,@price, @qty, @total, @dea_cust_id,@transaction_number, @added_date, @added_by)";
                //Passing the value to the sql query
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Passing the value using parameters
                cmd.Parameters.AddWithValue("@product_name",td.product_name);
                cmd.Parameters.AddWithValue("@price", td.price);
                cmd.Parameters.AddWithValue("@qty", td.qty);
                cmd.Parameters.AddWithValue("@total", td.total);
                cmd.Parameters.AddWithValue("@dea_cust_id", td.dea_cust_id);
                cmd.Parameters.AddWithValue("@transaction_number", td.transaction_number);
                cmd.Parameters.AddWithValue("@added_date", td.added_date);
                cmd.Parameters.AddWithValue("@added_by", td.added_by);
                //Open database connection
                conn.Open();
                //declare the integer variable and execute the query
                int rows=cmd.ExecuteNonQuery();
                //If rows is greater than 0 then the query executed successfully,else it will be less than 0
                if (rows> 0)
                {
                    //Query executed successfully
                    isSuccess = true;
                }
                else
                {
                    //Failed to execute the query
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
        #region Method to display transaction details based on tranasaction number
        public DataTable DisplayTransactionBasedOnID(int id)
        {
            DataTable dt = new DataTable();
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "SELECT id,product_name,price,qty,total FROM tbl_transaction_detail WHERE transaction_number='"+id+"'";
                SqlCommand cmd = new SqlCommand(sql, conn);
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
        #region Method to delete Transasction detail
        public bool DeleteTD(int ID)
        {
            SqlConnection conn = new SqlConnection(myconnstrng);
            bool isSuccess = false;
            try
            {
                string sql = "DELETE FROM tbl_transaction_detail WHERE id='" + ID + "'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows>0)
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
        #region Method to Update Qty and total
        public bool UpdateQtyandTotal (decimal NewQty,decimal NewTotal, int TDid)
        {
            SqlConnection conn = new SqlConnection(myconnstrng);
            bool isSuccess = false;
            try
            {
                string sql = "UPDATE tbl_transaction_detail SET qty='" + NewQty + "',total='" + NewTotal + "' WHERE id='" + TDid + "'";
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
            catch(Exception ex)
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
