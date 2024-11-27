using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject.DAL
{
    public class FakeProductDB : IProductDAL
    {
        private List<Product> products = new List<Product>();

        public bool AddProduct(Product product)
        {
            products.Add(product);
            return true;
        }

        public bool UpdateProduct(Product product)
        {
            var existingProduct = products.Find(p => p.Id == product.Id);
            if (existingProduct != null)
            {
                products.Remove(existingProduct);
                products.Add(product);
                return true;
            }
            return false;
        }

        public bool DeleteProduct(Product product)
        {
            return products.Remove(product);
        }

        public Product GetProductInfo(int id)
        {
            return products.Find(p => p.Id == id);
        }

        public List<Product> GetAllProducts()
        {
            return new List<Product>(products);
        }

        public List<string> GetProductImages(int productId)
        {
            return new List<string> { "image1.jpg", "image2.jpg" };
        }

        public void AddProductImage(int productId, string imageUrl)
        {
            // no need to store the image in this fake class.
        }
    }
}
