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
    internal class productsDAL
    {
        //Creating static string method for database connection
        static string myconnstrng = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        #region Select method for product module
        public DataTable Select()
        {
            //Create sql connection to connect database
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Datatable to hold the data from database
            DataTable dt = new DataTable();
            try
            {
                //Writing the query to select all the products from the database
                string sql = "SELECT * FROM tbl_products";
                SqlCommand cmd= new SqlCommand(sql, conn);
                //sql data adapter to hold the value from database temporarily
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //Open database connection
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
        #region Method to insert product in database
        public bool Insert(productsBLL p)
        {
            //Creating boolean variable and set its default value to false
            bool isSuccess = false;
            //sql connection for database
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                //sql query to insert product into database
                string sql = "INSERT INTO tbl_products (name,category,description,price,qty,added_date,added_by) VALUES (@name,@category,@description,@price,@qty,@added_date,@added_by)";
                //Create sql command to pass the values
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Passing the values through parameters
                cmd.Parameters.AddWithValue("@name", p.name);
                cmd.Parameters.AddWithValue("@category", p.category);
                cmd.Parameters.AddWithValue("@description", p.description);
                cmd.Parameters.AddWithValue("@price", p.price);
                cmd.Parameters.AddWithValue("@qty", p.qty);
                cmd.Parameters.AddWithValue("@added_date", p.added_date);
                cmd.Parameters.AddWithValue("@added_by", p.added_by);
                //Opening the database connection
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                //If the query is executed successfully then the value of rows will be greater than 0,else it will be less than zero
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
        #region Method to update product in database
        public bool Update (productsBLL p)
        {
            //Create a boolean variable and set its default value to false
            bool isSuccess = false;
            //Create sql connection for database
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                //Writing sql query to update product in database
                string sql = "UPDATE tbl_products SET name=@name, category=@category, description=@description, price=@price, added_date=@added_date, added_by=@added_by WHERE id=@id";
                //Create sql command to pass the value to query
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Passing the value using parameters
                cmd.Parameters.AddWithValue("@name", p.name);
                cmd.Parameters.AddWithValue("@category", p.category);
                cmd.Parameters.AddWithValue("@description", p.description);
                cmd.Parameters.AddWithValue("@price", p.price);
                cmd.Parameters.AddWithValue("@qty", p.qty);
                cmd.Parameters.AddWithValue("@added_date", p.added_date);
                cmd.Parameters.AddWithValue("@added_by", p.added_by);
                cmd.Parameters.AddWithValue("@id", p.id);
                //Open database connection
                conn.Open();
                //Ceate int to check if the query executed or not
                int rows = cmd.ExecuteNonQuery();
                //If the query executed successfully then the value of rows will be greater than 0,else it will be less than 0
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
        #region Method to delete product from database
        public bool Delete (productsBLL p)
        {
            //Create a boolean variable and set its default value to false
            bool isSuccess = false;
            //Create sql connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                //Write Query to delete product from database
                string sql = "DELETE FROM tbl_products WHERE id=@id";
                //sql command to pass the value
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Passing the value using cmd
                cmd.Parameters.AddWithValue("@id", p.id);
                //Open the database connection
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                //If the query executed successfully then the value of rows will be greater than 0,else it will be less than 0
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
        #region Search method for product module
        public DataTable Search(string keywords)
        {
            //sql connection for database connection
            SqlConnection conn=new SqlConnection(myconnstrng);
            //Creating data table variable and return it 
            DataTable dt = new DataTable();
            try
            {
                //Writing sql query to search for product
                string sql = "SELECT * FROM tbl_products WHERE id LIKE '%" + keywords + "%' OR name LIKE '%"+keywords+ "%' OR category LIKE '%"+keywords+ "%'";
                //sql command to execute the query
                SqlCommand cmd = new SqlCommand(sql, conn);
                //sql data adapter to hold data from database
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //Open database connection
                conn.Open();
                //Passing the value from adapter to dt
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
        #region Method to search product in transaction module
        public productsBLL GetProductsForTransaction (string keyword)
        {
            //Create an object and return it
            productsBLL p = new productsBLL();
            //Create sql connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Create datatable to store data temporarily
            DataTable dt = new DataTable();
            try
            {
                //Write the query to get details
                string sql = "SELECT name,price,qty FROM tbl_products WHERE id LIKE '%" + keyword+"%' OR name LIKE '%"+keyword+"%'";
                //Create sql data adapter
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                //Open the database connection
                conn.Open();
                //Passing the value from adapter to datatable
                adapter.Fill(dt);
                //If we have any values on dt then set the value to productBLL
                if (dt.Rows.Count > 0)
                {
                    p.name = dt.Rows[0]["name"].ToString();
                    p.price = decimal.Parse(dt.Rows[0]["price"].ToString());
                    p.qty = decimal.Parse(dt.Rows[0]["qty"].ToString());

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
            return p;
        }
        #endregion
        #region Method to get product id based on name
        public productsBLL GetproductIDfromname(string ProductName)
        {
            //First create an object and return it
            productsBLL p = new productsBLL();
            //sql connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Datatable to hold the data temporarily
            DataTable dt = new DataTable();
            try
            {
                //Write the query to get the id from name
                string sql = "SELECT id FROM tbl_products WHERE name='" + ProductName + "'";
                //execute the query
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                //Open the connection
                conn.Open();
                //Passing the value to the datatable
                adapter.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    //Passing the value from dt to dc
                    p.id = int.Parse(dt.Rows[0]["id"].ToString());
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
            return p;
        }
        #endregion
        #region Method to get current quantity from database based on product id
        public decimal GetProdcutQty(int ProductID)
        {
            //Creating sql connection 
            SqlConnection conn=new SqlConnection(myconnstrng);
            //Creating decimal variable and return its value
            decimal qty = 0;
            //Creating datatable to hold the data temporarily
            DataTable dt = new DataTable();
            try
            {
                //Write the query to get qty based on product id
                string sql = "SELECT qty FROM tbl_products WHERE id=" + ProductID;
                //Create sql command
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Creating sql data adapter to execute the query
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //Open database connection
                conn.Open();
                //Passing the data to datatable
                adapter.Fill(dt);
                //Check if the datatable has value or not
                if (dt.Rows.Count > 0)
                {
                    qty = decimal.Parse(dt.Rows[0]["qty"].ToString());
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
            return qty;
        }
        #endregion
        #region Method to update quantity 
        public bool UpdateQuantity (int ProductID,decimal Qty)
        {
            //Creating sql connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Ceating boolean variable and set its default value to false
            bool success = false;
            try
            {
                //Write the sql query to update quantity
                string sql = "UPDATE tbl_products SET qty=@Qty WHERE id=@id";
                //Sql command to pass value into the query
                SqlCommand cmd = new SqlCommand(sql, conn);
                //Passing the value using parameters
                cmd.Parameters.AddWithValue("@Qty", Qty);
                cmd.Parameters.AddWithValue("@id", ProductID);
                //Open database connection
                conn.Open();
                //Creating int variable to check wether the command executed successfully or not
                int rows = cmd.ExecuteNonQuery();
                if (rows>0)
                {
                    //Query executed successfully
                    success = true;
                }
                else
                {
                    //Failed to execute query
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
        #region Method to increase product 
        public bool IncreaseProduct(int ProductID, decimal IncreaseQty)
        {
            //Create boolean variable and set its value to false
            bool success=false;
            //sql connection
            SqlConnection conn=new SqlConnection(myconnstrng);
            try
            {
                //Get the current qty from database based on id
                decimal currentQty = GetProdcutQty(ProductID);
                //Increase the current quantity by the quantity purchased from dealer
                decimal NewQty = currentQty + IncreaseQty;
                //Update the product quantity now
                success = UpdateQuantity(ProductID,NewQty);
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
        #region Method to decrease product
        public bool DecreaseProduct(int ProductID,Decimal DecreaseQty)
        {
            //Create boolean variable and set its value to false
            bool success = false;
            //SQL connection 
            SqlConnection conn = new SqlConnection(myconnstrng);
            try
            {
                //Get the current producr quantity 
                decimal CurrentQty=GetProdcutQty(ProductID);
                //Decrease the quantity based on product
                decimal NewQty = CurrentQty - DecreaseQty;
                //Update the product in datbase
                success = UpdateQuantity(ProductID, NewQty);
            }
            catch (Exception ex)
            {
                MessageBox.Show (ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return success;
        }
        #endregion
        #region Method to display products based on category
        public DataTable DisplayproductsByCategory (string category)
        {
            //SQL connection
            SqlConnection conn = new SqlConnection(myconnstrng);
            //Create datatable and return it
            DataTable dt = new DataTable();
            try
            {
                //Write the query to display products based on ccategory
                string sql = "SELECT * FROM tbl_products WHERE category='" + category + "'";
                //SQL command to execute
                SqlCommand cmd = new SqlCommand(sql, conn);
                //hold the data 
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //Open connection
                conn.Open();
                //Passing to dt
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
    }
}
