using System;
using System.Collections.Generic;
using System.Text;
using BusinessObjects;
using DataAccessObjects;

namespace Repositories
{
    public class CategoryRepository : ICatergoryRepository
    {
        public List<Category> GetCategories() => CategoryDAO.GetCategories();
    }
}
