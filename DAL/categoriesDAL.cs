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
    internal class categoriesDAL
    {
        //Static string method for database connection string
        static string myconnstrng = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        #region Select method
        public DataTable Select()
        {
            //Creating database connection
            SqlConnection conn= new SqlConnection(myconnstrng);
            DataTable dt = new DataTable();
            try
            {
                //Writing sql query to get all the data from the database
                string sql = "SELECT * FROM tbl_categories";
                SqlCommand cmd = new SqlCommand(sql,conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //Open database connection
                conn.Open();
                //Adding the value from adapter to datatable dt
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
        #region Insert new category
        public bool Insert (categoriesBLL c)
        {
            //Create a boolean variable and set its default value to false
            bool isSuccess = false;
            //Connecting to database
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                //Writing sql query to add new category
                string sql = "INSERT INTO tbl_categories (title, description, added_date, added_by) VALUES (@title, @description, @added_date, @added_by)";
                //Creating sql command to pass values in our query
                SqlCommand cmd= new SqlCommand(sql,conn);
                //Passing values through parameter
                cmd.Parameters.AddWithValue("@title", c.title);
                cmd.Parameters.AddWithValue("@description", c.description);
                cmd.Parameters.AddWithValue("@added_date", c.added_date);
                cmd.Parameters.AddWithValue("@added_by", c.added_by);
                //Open database connection
                conn.Open();
                //Creating the int variables to execute query
                int rows = cmd.ExecuteNonQuery();
                //If the query is executed successfully then its value will be greater than 0,else it will be less than 0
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
        #region Update method
        public bool Update (categoriesBLL c)
        {
            //Creating boolean variables and set its default value to false
            bool isSuccess = false;
            //Creating sql connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                //Query to update category
                string sql = "UPDATE tbl_categories SET title=@title, description=@description, added_date=@added_date, added_by=@added_by WHERE id=@id";
                //sql command to pass values on sql query
                SqlCommand cmd = new SqlCommand(sql,conn);
                //Passing values using cmd
                cmd.Parameters.AddWithValue("@title", c.title);
                cmd.Parameters.AddWithValue("@description", c.description);
                cmd.Parameters.AddWithValue("@added_date", c.added_date);
                cmd.Parameters.AddWithValue("@added_by", c.added_by);
                cmd.Parameters.AddWithValue("@id", c.id);
                //Open database connection
                conn.Open();
                //Creating the int variables to execute query
                int rows = cmd.ExecuteNonQuery();
                //If the query is executed successfully then its value will be greater than 0,else it will be less than 0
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
        #region Delete category method
        public bool Delete (categoriesBLL c)
        {
           //Create a boolean variable and set it as false
            bool isSuccess = false;
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                string sql = "DELETE FROM tbl_categories WHERE id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Passing the value using cmd
                cmd.Parameters.AddWithValue("@id", c.id);
                //Open sqlconnection
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                //If the query is executed successfully then the value will be greater than0, else will be less than 0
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
        #region Method for search functionality
        public DataTable Search (string keywords)
        {
            //Creating connection for database connection
            SqlConnection conn= new SqlConnection (myconnstrng);
            //Creating datatable to hold the data from database temporarily
            DataTable dt = new DataTable();
            try
            {
                //sql query to search categories from database
                string sql = "SELECT * FROM tbl_categories WHERE id LIKE '%"+keywords+"%' OR title LIKE '%"+keywords+"%' OR description LIKE '%"+keywords+"%'";
                //Creating sql command to execute the query
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Getting the data from database
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //Open database connection
                conn.Open();
                //Passing values from adapter to data table dt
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
