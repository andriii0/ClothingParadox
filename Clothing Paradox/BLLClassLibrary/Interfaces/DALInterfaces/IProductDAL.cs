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
        bool AddProduct(Product product);
        bool UpdateProduct(Product product);
        bool DeleteProduct(Product product);
        Product GetProductInfo(int id);
        List<Product> GetAllProducts();
        public List<Product> SearchProducts(string search, bool? isVintage);
        public int CountProductsBySearch(string search, bool? isVintage);

        // methods for images
        List<string> GetProductImages(int productId);
        void AddProductImage(int productId, string imageUrl);
    }
}