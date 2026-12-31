using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoListDataAccessLayer;

namespace ToDoListBussinessLayer
{
    public  class clsCategory
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }

        public clsCategory()
        {
            CategoryID = -1;
            CategoryName = "";
        }

        private clsCategory(int categoryID, string categoryName)
        {
           this.CategoryID = categoryID;
           this.CategoryName = categoryName;
        }

        public static DataTable GetAllCategories()
        {
            return clsCategoryData.GetAllCategories();
        }

        public static clsCategory Find(int categoryID)
        {
            string CategoryName = "";

            bool IsFound = clsCategoryData.FindCategoryByID(categoryID, ref CategoryName);

            if (IsFound)
            {
                return new clsCategory(categoryID, CategoryName);
            }
            else
                return null;
        }

        public static clsCategory Find(string categoryName)
        {
            int categoryID = -1;

            bool IsFound = clsCategoryData.FindCategoryByName(categoryName, ref categoryID);

            if (IsFound)
            {
                return new clsCategory(categoryID, categoryName);
            }
            else
                return null;
        }

        public static string GetCategoryName(int categoryID)
        {
            return clsCategoryData.GetCategoryName(categoryID);
        }
    }
}
