using Billing_Management.BLL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace Billing_Management.DAL
{
    internal class DeaCustDAL
    {
        //Static string method for database connection
        static string myconnstrng = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        #region Select method for dealer and customer
        public DataTable Select()
        {
            //Create sql connection for database connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Create data table to store data from database and return it
            DataTable dt = new DataTable();
            try
            {
                //Writing sql query to select all dealer and customer from database
                string sql = "SELECT * FROM tbl_dea_cust";
                //Creating sql command to execute query
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Creating sqldata adapter to store data from database temporarily
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //Open the connection
                conn.Open();
                //Passing the value from sql data adapter to datatable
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
        #region Insert method to add details for dealer or customer 
        public bool Insert (DeaCustBLL dc)
        {
            //Creating sqlconnection
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Creating boolean varible and make its default value false then return it
            bool isSuccess = false;
            try
            {
                //Writing sql query to insert dealer or customer into database
                string sql = "INSERT INTO tbl_dea_cust (type, name, email, contact, address, added_date, added_by) VALUES (@type, @name, @email, @contact, @address, @added_date, @added_by)";
                //sql command to pass the value to query and execute
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Passing the value using parameters
                cmd.Parameters.AddWithValue("@type", dc.type);
                cmd.Parameters.AddWithValue("@name", dc.name);
                cmd.Parameters.AddWithValue("@email", dc.email);
                cmd.Parameters.AddWithValue("@contact", dc.contact);
                cmd.Parameters.AddWithValue("@address", dc.address);
                cmd.Parameters.AddWithValue("@added_date", dc.added_date);
                cmd.Parameters.AddWithValue("@added_by", dc.added_by);
                //Open database connection
                conn.Open();
                //Create integer variable to check if the query executed or not
                int rows = cmd.ExecuteNonQuery();
                //If the value of rows is greater than 0 it means the query executed successfully, else it will be less than 0
                if (rows > 0)
                {
                    //Query executed successfully
                    isSuccess = true;
                }
                else
                {
                    //Failed to execute query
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
        #region Update method for dealer or customer
        public bool Update (DeaCustBLL dc)
        {
            //sql connection 
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Creating boolean variable and return the value of it
            bool isSuccess = false;
            try
            {
                //Writing sql query to update the values of dealer or customer
                string sql = "UPDATE tbl_dea_cust SET type=@type, name=@name, email=@email, contact=@contact, address=@address, added_date=@added_date, added_by=@added_by WHERE id=@id";
                //Passing the value in the query and execute it
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Passing the value through parameters
                cmd.Parameters.AddWithValue("@type", dc.type);
                cmd.Parameters.AddWithValue("@name", dc.name);
                cmd.Parameters.AddWithValue("@email", dc.email);
                cmd.Parameters.AddWithValue("@contact", dc.contact);
                cmd.Parameters.AddWithValue("@address", dc.address);
                cmd.Parameters.AddWithValue("@added_date", dc.added_date);
                cmd.Parameters.AddWithValue("@added_by", dc.added_by);
                cmd.Parameters.AddWithValue("@id", dc.id);
                //Open the connection to allow the update
                conn.Open();
                //Creating integer variable to check if the query executed successfully
                int rows = cmd.ExecuteNonQuery();
                //If the query executed successfully then the value of 0 will be greater than0, else it will be less than 0
                if (rows > 0)
                {
                    //Query executed successfully 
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
        #region Delete method for dealer or customer
        public bool Delete (DeaCustBLL dc)
        {
            //sql connection to cnnect to database
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Creating boolean variable and set its default value false and return it
            bool isSuccess = false;
            try
            {
                //Writing sql query to delete the dealer or the customer
                string sql = "DELETE FROM tbl_dea_cust WHERE id=@id";
                //Creating sql command to pass the value and execute the query
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Passing the value 
                cmd.Parameters.AddWithValue("@id", dc.id);
                //Open the connection
                conn.Open();
                //Creating integer to check if the query executed successfully or not
                int rows = cmd.ExecuteNonQuery();
                //If the query executed successfully then the value of rows will be greater than 0, else it will be less than 0
                if (rows > 0)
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
        #region Search method for dealer or customer module
        public DataTable Search(string keyword)
        {
            //Create sql connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Create datatable and return its value
            DataTable dt = new DataTable();
            try
            {
                //Writing the code to search for dealer or customer
                string sql = "SELECT * FROM tbl_dea_cust WHERE id LIKE '%" + keyword + "%' OR type LIKE '%"+keyword+"%' OR name LIKE '%"+keyword+"%'";
                //sql command t execute the query
                SqlCommand cmd = new SqlCommand(sql, conn);
                //sql data adapter to hold data tmporarily
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //Opening the connection
                conn.Open();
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
        #region Method to search for dealer or customer for transaction module
        public DeaCustBLL SearchDealerCustomerForTransaction(string keyword)
        {
            //Create an object for deacustbll class
            DeaCustBLL dc = new DeaCustBLL();
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Create datatable to hold the value temporarily
            DataTable dt = new DataTable();
            try
            {
                //Writing the query to search for dealer or customer
                string sql = "SELECT name,email,contact,address FROM tbl_dea_cust WHERE id LIKE '%"+keyword+"%' OR name LIKE '%"+keyword+"%'";
                //Create sqldadtaadapter to execute the query
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                //Open the connection
                conn.Open();
                //Transfer the data from sql data adapter to data table
                adapter.Fill(dt);
                //If we have values on datatable then we need to save it in dealercustomer bll
                if (dt.Rows.Count > 0)
                {
                    dc.name = dt.Rows[0]["name"].ToString();
                    dc.email = dt.Rows[0]["email"].ToString();
                    dc.contact = dt.Rows[0]["contact"].ToString();
                    dc.address = dt.Rows[0]["address"].ToString();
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
            return dc;
        }
        #endregion
        #region Method to get id of dealer or customer based on name
        public DeaCustBLL GetdeacustIDfromname (string name)
        {
            //First create an object and return it
            DeaCustBLL dc = new DeaCustBLL();
            //sql connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Datatable to hold the data temporarily
            DataTable dt = new DataTable();
            try
            {
                //Write the query to get the id from name
                string sql = "SELECT id FROM tbl_dea_cust WHERE name='"+name+"'";
                //execute the query
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                //Open the connection
                conn.Open();
                //Passing the value to the datatable
                adapter.Fill(dt);
                if (dt.Rows.Count>0)
                {
                    //Passing the value from dt to dc
                    dc.id = int.Parse(dt.Rows[0]["id"].ToString());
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
            return dc;
        }
        #endregion
    }
}
