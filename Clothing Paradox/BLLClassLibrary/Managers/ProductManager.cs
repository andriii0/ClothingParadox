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

        ProductManager(IProductDAL productDAL)
        {
            this.productDAL = productDAL;
        }

        public void AddProduct(Product product)
        {
            productDAL.AddProduct(product);
        }

        public void EditProduct(Product product)
        {
            productDAL.UpdateProduct(product);
        }

        public void DeleteProduct(Product product)
        {
            productDAL.DeleteProduct(product);
        }

        public string GetProductInfo(int id)
        {
            string info = productDAL.GetProductInfo(id);
            return info;
        }
    }
}
