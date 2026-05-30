using System;
using System.Collections.Generic;
using System.Text;
using BusinessObjects;

namespace Services
{
    public interface IProductService
    {
        void SaveProduct(Product p);
        void DeleteProduct(Product p);
        void UpdateProduct(Product p);
        List<Product> GetAllProducts();
        Product GetProductById(int id);
    }
}
