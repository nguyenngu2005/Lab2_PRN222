using System;
using System.Collections.Generic;
using System.Text;
using BusinessObjects;

namespace Repositories
{
    public interface ICatergoryRepository
    {
        List<Category> GetCategories();
    }
}
