using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoListDataAccessLayer
{
    public class clsCategoryData
    {
        public static DataTable GetAllCategories()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "select * from Categories order by CategoryID";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open(); 
                
                SqlDataReader reader = command.ExecuteReader(); 
                
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                throw new Exception("خطأ أثناء جلب الفئات: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        static public bool FindCategoryByID(int CategoryID, ref string CategoryName)
        {

            bool IsExists = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string Query = @"Select * From Categories
                            Where CategoryID = @CategoryID"; ;

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@CategoryID", CategoryID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    CategoryName = (string)Reader["CategoryName"];
                    IsExists = true;
                }
                Reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return IsExists;
        }

        static public bool FindCategoryByName(string CategoryName, ref int CategoryID)
        {
            bool IsExists = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string Query = @"Select * From Categories
                            Where CategoryName = @CategoryName";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@CategoryName", CategoryName);

            try
            {

                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    CategoryID = (int)Reader["CategoryID"];
                    IsExists = true;
                }

                Reader.Close();
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return IsExists;
        }

        public static string GetCategoryName(int CategoryID)
        {
            string CategoryName = null;

            SqlConnection Connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"select CategoryName from Categories 
                               where CategoryID = @CategoryID";

            SqlCommand command = new SqlCommand(query, Connection);
            command.Parameters.AddWithValue("@CategoryID", CategoryID);

            try
            {

                Connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null)
                {
                    CategoryName = Result.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return CategoryName;
        }

    }
}
