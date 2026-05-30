using System;
using System.Collections.Generic;
using System.Text;
using BusinessObjects;
using Repositories;

namespace Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICatergoryRepository iCatergoryRepository;

        public CategoryService()
        {
            iCatergoryRepository = new CategoryRepository();
        }

        public List<Category> GetCategories()
        {
            return iCatergoryRepository.GetCategories();
        }
    }
}
