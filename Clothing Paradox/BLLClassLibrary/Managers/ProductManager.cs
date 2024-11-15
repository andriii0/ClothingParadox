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

        public bool AddProduct(Product product)
        {
            return productDAL.AddProduct(product);
        }

        public bool UpdateProduct(Product product)
        {
            return productDAL.UpdateProduct(product);
        }

        public bool DeleteProduct(Product product)
        {
            return productDAL.DeleteProduct(product);
        }

        public Product GetProductInfo(int id)
        {
            return productDAL.GetProductInfo(id);
        }


        public List<Product> GetAllProducts()
        {
            return productDAL.GetAllProducts();
        }
    }
}
