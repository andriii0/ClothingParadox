using BLLClassLibrary.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Enums;

namespace BLLClassLibrary.Interfaces.DALInterfaces
{
    public interface IProductDAL
    {
        bool AddProduct(Product product);
        bool UpdateProduct(Product product);
        bool DeleteProduct(Product product);
        Product GetProductInfo(int id);
        List<Product> GetAllProducts();
        List<Product> SearchProductsPaged(string search, bool? isVintage, int skip, int take);
        List<Product> SearchProductsPaged(string? name, string? brand, string? collectionName, bool? includeVintage, Condition? condition, List<Tag>? tags, int skip, int take);
        bool ProductExists(string name, string brand);
        int CountProductsBySearch(string search, bool? isVintage);

        int CountProductsBySearch(string? name, string? brand, string? collectionName, bool? includeVintage, Condition? condition, List<Tag>? tags);
    }
}