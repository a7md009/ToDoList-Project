using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoListDataAccessLayer;

namespace ToDoListBussinessLayer
{
    public class clsTask
    {
        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public clsCategory Category;

        public int TaskID { set; get; }
        public string TaskName { set; get; }
        public int CategoryID { set; get; }
        public DateTime StartDate { set; get; }
        public DateTime DeadLine { set; get; }
        public string Description { set; get; }
        public bool IsCompleted { set; get; }

        public clsTask()
        {
            this.TaskID = -1;
            this.TaskName = "";
            this.CategoryID = -1;
            this.StartDate = DateTime.Now;
            this.DeadLine = DateTime.Now;
            this.Description = "";
            this.IsCompleted = false;
            
            Mode = enMode.AddNew;
        }

        private clsTask(int TaskID, string TaskName, int CategoryID, DateTime StartDate, DateTime DeadLine, string Description,
            bool IsCompleted)
        {
            this.TaskID = TaskID;
            this.TaskName = TaskName;
            this.CategoryID = clsCategory.Find(CategoryID).CategoryID;
            this.StartDate = StartDate;
            this.DeadLine = DeadLine;
            this.Description = Description;
            this.IsCompleted = IsCompleted;

            //To Save Object From Category
            Category = clsCategory.Find(CategoryID);

            Mode = enMode.Update;
        }

        private bool _AddNewTask()
        {
            this.TaskID = clsTaskData.AddNewTask(this.TaskName,this.CategoryID,this.StartDate, this.DeadLine,this.Description,this.IsCompleted);

            return (this.TaskID != -1);
        }

        private bool _UpdateTask()
        {
            return clsTaskData.UpdateTask(this.TaskID,this.TaskName,this.CategoryID, this.StartDate,this.DeadLine,this.Description, this.IsCompleted);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTask())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateTask();

                default:
                    return false; 
            }
        }

        public static DataTable GetAllTask()
        {
            return clsTaskData.GetAllTasks();
        }

        public static bool DeleteTask(int TaskID)
        {
            return clsTaskData.DeleteTask(TaskID);
        }

        public static bool  SetIsCompleted(int TaskID)
        {
            return clsTaskData.SetIsCompleted(TaskID);
        }

        public static DataTable GetAllPendingTask()
        {
            return clsTaskData.GetAllPendingTasks();
        }

        public static DataTable GetAllCompletedTask()
        {
            return clsTaskData.GetAllCompletedTasks();
        }

        public static clsTask Find(int TaskID)
        {
            string TaskName = "", Description = "";
            int CategoryID = 0;
            DateTime StartDate = DateTime.Now, DeadLine = DateTime.Now;
            bool IsCompleted = false;

            bool IsFound = clsTaskData.GetTaskInfoByID(TaskID, ref TaskName, ref CategoryID, ref StartDate,
            ref DeadLine, ref Description, ref IsCompleted);

            if(IsFound)
            {
                //we return new object of that Task with the right data

                return new clsTask(TaskID, TaskName, CategoryID, StartDate, DeadLine, Description, IsCompleted);
            }
            else
            {
                return null;
            }
        }

        public static bool IsTaskExist(string TaskName)
        {
            return clsTaskData.IsTaskExist(TaskName);
        }

        public static DataTable GetAllTaskNames()
        {
            return clsTaskData.GetAllTaskName();
        }
    }
}
