using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoListDataAccessLayer
{
    public class clsTaskData
    {
        public static DataTable GetAllTasks()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"
                           SELECT 
                               [Task].TaskID, 
                               [Task].TaskName, 
                               Categories.CategoryName, 
                               [Task].StartDate, 
                               [Task].DeadLine, 
                               [Task].Description, 
                               [Task].IsCompleted
                           FROM 
                               Categories
                           INNER JOIN 
                               [Task] ON Categories.CategoryID = [Task].CategoryID
                             ";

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
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static int AddNewTask(string TaskName, int CategoryID, DateTime StartDate, DateTime DeadLine, string Description, 
            bool IsCompleted)
        {
            //this function will return the new task id if succeeded and -1 if not.
            int TaskID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);


            string query = @"INSERT INTO  Task                                           
                                             (TaskName
                                             ,CategoryID
                                             ,StartDate
                                             ,DeadLine
                                             ,Description
                                             ,IsCompleted)
                                              VALUES
                                             (@TaskName
                                             ,@CategoryID
                                             ,@StartDate
                                             ,@DeadLine
                                             ,@Description
                                             ,@IsCompleted);
                                              SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TaskName", TaskName);
            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            command.Parameters.AddWithValue("@StartDate", StartDate);
            command.Parameters.AddWithValue("@DeadLine", DeadLine);

            if (Description != "" && Description != null)
                command.Parameters.AddWithValue("@Description", Description);
            else
                command.Parameters.AddWithValue("@Description", System.DBNull.Value);

            command.Parameters.AddWithValue("@IsCompleted", IsCompleted);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    TaskID = insertedID;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return TaskID;
        }

        public static bool UpdateTask(int TaskID, string TaskName, int CategoryID, DateTime StartDate, DateTime DeadLine, string Description, bool IsCompleted)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"UPDATE Task
                            SET TaskName = @TaskName
                               ,CategoryID = @CategoryID
                               ,StartDate = @StartDate
                               ,DeadLine = @DeadLine
                               ,Description = @Description
                               ,IsCompleted = @IsCompleted
                          WHERE TaskID = @TaskID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TaskID", TaskID);
            command.Parameters.AddWithValue("@TaskName", TaskName);
            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            command.Parameters.AddWithValue("@StartDate", StartDate);
            command.Parameters.AddWithValue("@DeadLine", DeadLine);

            if (Description != "" && Description != null)
                command.Parameters.AddWithValue("@Description", Description);
            else
                command.Parameters.AddWithValue("@Description", System.DBNull.Value);

            command.Parameters.AddWithValue("@IsCompleted", IsCompleted);

            try
            {
                connection.Open();
                rowsaffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return (rowsaffected > 0);
        }

        public static bool DeleteTask(int TaskID)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"DELETE FROM Task
                             WHERE TaskID = @TaskID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TaskID", TaskID);

            try
            {
                connection.Open();
                rowsaffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return (rowsaffected > 0);
        }      

        public static bool SetIsCompleted(int TaskID)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"UPDATE Task
                            SET 
                             IsCompleted = 1
                          WHERE TaskID = @TaskID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TaskID", TaskID);

            try
            {
                connection.Open();
                rowsaffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return (rowsaffected > 0);
        }

        public static DataTable GetAllPendingTasks()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"
                           SELECT 
                               [Task].TaskID, 
                               [Task].TaskName, 
                               Categories.CategoryName, 
                               [Task].StartDate, 
                               [Task].DeadLine, 
                               [Task].Description, 
                               [Task].IsCompleted
                           FROM 
                               Categories
                           INNER JOIN 
                               [Task] ON Categories.CategoryID = [Task].CategoryID
                           WHERE 
                               [Task].IsCompleted = 0";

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
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static DataTable GetAllCompletedTasks()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"
                           SELECT 
                               [Task].TaskID, 
                               [Task].TaskName, 
                               Categories.CategoryName, 
                               [Task].StartDate, 
                               [Task].DeadLine, 
                               [Task].Description, 
                               [Task].IsCompleted
                           FROM 
                               Categories
                           INNER JOIN 
                               [Task] ON Categories.CategoryID = [Task].CategoryID
                           WHERE 
                               [Task].IsCompleted = 1";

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
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static bool GetTaskInfoByID(int TaskID, ref string TaskName, ref int CategoryID, ref DateTime StartDate, 
            ref DateTime DeadLine, ref string Description, ref bool IsCompleted)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "select * from Task where TaskID = @TaskID";

            SqlCommand command = new SqlCommand(query,connection);

            command.Parameters.AddWithValue("@TaskID", TaskID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found 

                    isFound = true;

                    TaskName = (string)reader["TaskName"];
                    CategoryID = (int)reader["CategoryID"];
                    StartDate = (DateTime)reader["StartDate"];
                    DeadLine = (DateTime)reader["DeadLine"];

                    if (reader["Description"] != DBNull.Value)
                    {
                        Description = (string)reader["Description"];
                    }
                    else
                    {
                        Description = "";
                    }

                    IsCompleted = (bool)reader["IsCompleted"];
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static bool IsTaskExist(string TaskName)
        {
            bool IsExist = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"Select IsExist = 1 
                             From Task
                             where TaskName = @TaskName";

            SqlCommand command = new SqlCommand(query,connection);

            command.Parameters.AddWithValue("@TaskName", TaskName);

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();
                IsExist = (Result != null);
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return IsExist;
        }

        public static DataTable GetAllTaskName()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "select TasKName from Task";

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
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }
    } 
}
            