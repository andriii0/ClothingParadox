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
        int? AddProduct(Product product);
        int? UpdateProduct(Product product);
        void DeleteProduct(Product product);
        Product GetProductInfo(int id);
        List<Product> GetAllProducts();

        // methods for images
        List<string> GetProductImages(int productId);
        void AddProductImage(int productId, string imageUrl);
    }
}