using System;
using System.Collections.Generic;
using System.Text;
using BusinessObjects;
using Repositories;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository iProductRepository;

        public ProductService()
        {
            iProductRepository = new ProductRepository();
        }

        public void SaveProduct(Product p)
        {
            iProductRepository.SaveProduct(p);
        }

        public void DeleteProduct(Product p)
        {
            iProductRepository.DeleteProduct(p);
        }

        public void UpdateProduct(Product p)
        {
            iProductRepository.UpdateProduct(p);
        }

        public List<Product> GetAllProducts()
        {
            return iProductRepository.GetProducts();
        }

        public Product GetProductById(int id)
        {
            return iProductRepository.GetProductById(id);
        }
    }
}
