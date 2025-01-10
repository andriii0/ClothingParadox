using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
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

        public List<Product> SearchProductsPaged(string search, bool? isVintage, int skip, int take)
        {
            var filteredProducts = products.AsEnumerable();

            if (isVintage.HasValue)
            {
                filteredProducts = filteredProducts.Where(p => isVintage.Value && p is VintageProduct || !isVintage.Value && p is DefaultProduct);
            }

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                filteredProducts = filteredProducts.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(search)) ||
                    (p.Brand != null && p.Brand.ToLower().Contains(search)) ||
                    (p.Description != null && p.Description.ToLower().Contains(search)) ||
                    (p.MadeOf != null && p.MadeOf.ToLower().Contains(search)) ||
                    (p.OriginCountry != null && p.OriginCountry.ToLower().Contains(search)) ||
                    p.Price.ToString().Contains(search) ||
                    p.AmountInStock.ToString().Contains(search) ||
                    (p.Tags != null && p.Tags.Any(t => t.Name.ToLower().Contains(search))) ||
                    (p is VintageProduct vp && vp.Condition.ToString().ToLower().Contains(search)));
            }

            return filteredProducts.Skip(skip).Take(take).ToList();
        }

        public List<Product> SearchProductsPaged(string? name, string? brand, string? collectionName, bool? includeVintage, Condition? condition, List<Tag>? tags, int skip, int take)
        {
            var filteredProducts = products.AsEnumerable();

            if (!string.IsNullOrEmpty(name))
            {
                filteredProducts = filteredProducts.Where(p => p.Name != null && p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(brand))
            {
                filteredProducts = filteredProducts.Where(p => p.Brand != null && p.Brand.Contains(brand, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(collectionName))
            {
                filteredProducts = filteredProducts.Where(p =>
                    p is DefaultProduct dp && dp.CollectionName != null && dp.CollectionName.Contains(collectionName, StringComparison.OrdinalIgnoreCase));
            }

            if (includeVintage.HasValue)
            {
                filteredProducts = filteredProducts.Where(p => includeVintage.Value && p is VintageProduct || !includeVintage.Value && p is DefaultProduct);
            }

            if (condition.HasValue)
            {
                filteredProducts = filteredProducts.Where(p => p is VintageProduct vp && vp.Condition == condition.Value);
            }

            if (tags != null && tags.Count > 0)
            {
                var tagIds = tags.Select(t => t.Id).ToList();
                filteredProducts = filteredProducts.Where(p => p.Tags != null && p.Tags.Any(t => tagIds.Contains(t.Id)));
            }

            return filteredProducts.Skip(skip).Take(take).ToList();
        }

        public bool ProductExists(string name, string brand)
        {
            return products.Any(p => p.Name?.Equals(name, StringComparison.OrdinalIgnoreCase) == true &&
                                     p.Brand?.Equals(brand, StringComparison.OrdinalIgnoreCase) == true);
        }

        public int CountProductsBySearch(string search, bool? isVintage)
        {
            var filteredProducts = products.AsEnumerable();

            if (isVintage.HasValue)
            {
                filteredProducts = filteredProducts.Where(p => isVintage.Value && p is VintageProduct || !isVintage.Value && p is DefaultProduct);
            }

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                filteredProducts = filteredProducts.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(search)) ||
                    (p.Brand != null && p.Brand.ToLower().Contains(search)) ||
                    (p.Description != null && p.Description.ToLower().Contains(search)) ||
                    (p.MadeOf != null && p.MadeOf.ToLower().Contains(search)) ||
                    (p.OriginCountry != null && p.OriginCountry.ToLower().Contains(search)) ||
                    p.Price.ToString().Contains(search) ||
                    p.AmountInStock.ToString().Contains(search) ||
                    (p.Tags != null && p.Tags.Any(t => t.Name.ToLower().Contains(search))) ||
                    (p is VintageProduct vp && vp.Condition.ToString().ToLower().Contains(search)));
            }

            return filteredProducts.Count();
        }

        public int CountProductsBySearch(string? name, string? brand, string? collectionName, bool? includeVintage, Condition? condition, List<Tag>? tags)
        {
            var filteredProducts = products.AsEnumerable();

            if (!string.IsNullOrEmpty(name))
            {
                filteredProducts = filteredProducts.Where(p => p.Name != null && p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(brand))
            {
                filteredProducts = filteredProducts.Where(p => p.Brand != null && p.Brand.Contains(brand, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(collectionName))
            {
                filteredProducts = filteredProducts.Where(p =>
                    p is DefaultProduct dp && dp.CollectionName != null && dp.CollectionName.Contains(collectionName, StringComparison.OrdinalIgnoreCase));
            }

            if (includeVintage.HasValue)
            {
                filteredProducts = filteredProducts.Where(p => includeVintage.Value && p is VintageProduct || !includeVintage.Value && p is DefaultProduct);
            }

            if (condition.HasValue)
            {
                filteredProducts = filteredProducts.Where(p => p is VintageProduct vp && vp.Condition == condition.Value);
            }

            if (tags != null && tags.Count > 0)
            {
                var tagIds = tags.Select(t => t.Id).ToList();
                filteredProducts = filteredProducts.Where(p => p.Tags != null && p.Tags.Any(t => tagIds.Contains(t.Id)));
            }

            return filteredProducts.Count();
        }
    }
}
