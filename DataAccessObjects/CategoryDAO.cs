using System;
using System.Collections.Generic;
using System.Text;
using BusinessObjects;

namespace DataAccessObjects
{
    public class CategoryDAO
    {
        public static List<Category> GetCategories()
        {
            var listcategories = new List<Category>();
            try
            {
                using var context = new MyStoreContext();
                listcategories = context.Categories.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return listcategories ;
        }
    }
}
