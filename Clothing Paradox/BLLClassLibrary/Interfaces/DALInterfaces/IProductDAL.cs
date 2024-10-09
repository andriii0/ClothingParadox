using BLLClassLibrary.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Interfaces.DALInterfaces
{
    public interface IProductDAL
    {
        public int? AddProduct(Product product);
        public int? UpdateProduct(Product product);
        public void DeleteProduct(Product product);
        public Product GetProductInfo(int id);
        public List<Tag> GetProductTags(int id);
        public List<Product> GetAllProducts();

    }
}
