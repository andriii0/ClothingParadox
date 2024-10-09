using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;

namespace BLLClassLibrary.Managers
{
    public class ProductManager
    {
        private IProductDAL productDAL;

        public ProductManager(IProductDAL productDAL)
        {
            this.productDAL = productDAL;
        }

        public int? AddProduct(Product product)
        {
            return productDAL.AddProduct(product);
        }

        public int? UpdateProduct(Product product)
        {
            return productDAL.UpdateProduct(product);
        }

        public void DeleteProduct(Product product)
        {
            productDAL.DeleteProduct(product);
        }

        public Product GetProductInfo(int id)
        {
            return productDAL.GetProductInfo(id);
        }

        public List<Tag> GetProductTags(int id)
        {
            return productDAL.GetProductTags(id);
        }

        public List<Product> GetAllProducts()
        {
            return productDAL.GetAllProducts();
        }
    }
}
