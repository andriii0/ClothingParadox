using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Interfaces.DALInterfaces;

namespace BLLClassLibrary.Managers
{
    public class ProductManager
    {
        private IProductDAL productDAL;
        private IProductImageDAL imageDal;
        private DiscountManager discountManager;

        public ProductManager(IProductDAL productDAL, IProductImageDAL imageDal, DiscountManager discountManager)
        {
            this.productDAL = productDAL;
            this.imageDal = imageDal;
            this.discountManager = discountManager;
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
            Product product = productDAL.GetProductInfo(id);
            ApplyDiscountToProduct(product);
            return product;
        }


        public List<Product> GetAllProducts()
        {
            List <Product> products = productDAL.GetAllProducts();

            return products;
        }

        public List<Product> SearchProductsPaged(string search, bool? isVintage, int skip, int take)
        {
            List<Product> products = productDAL.SearchProductsPaged(search, isVintage, skip, take);

            foreach (Product product in products)
            {
                ApplyDiscountToProduct(product);
            }

            return products;
        }

        public List<Product> SearchProductsPaged(string? name, string? brand, string? collectionName, bool? includeVintage, Condition? condition, List<Tag>? tags, int skip, int take)
        {
            List<Product> products = productDAL.SearchProductsPaged(name, brand, collectionName, includeVintage, condition, tags, skip, take);
            foreach (Product product in products)
            {
                ApplyDiscountToProduct(product);
            }

            return products;
        }

        public bool ProductExists(string name, string brand)
        {
            return productDAL.ProductExists(name, brand);
        }


        public int CountProductsBySearch(string search, bool? isVintage)
        {
            return productDAL.CountProductsBySearch(search, isVintage);
        }

        public int CountProductsBySearch(string? name, string? brand, string? collectionName, bool? includeVintage, Condition? condition, List<Tag>? tags)
        {
            return productDAL.CountProductsBySearch(name, brand, collectionName, includeVintage, condition, tags);
        }


        public void UpdateProductStock(int productId, int quantityChange)
        {
            Product product = GetProductInfo(productId);

            if (product == null)
                throw new InvalidOperationException("Product not found.");

            product.AmountInStock += quantityChange;

            if (product.AmountInStock < 0)
                throw new InvalidOperationException("Stock cannot be negative.");

            UpdateProduct(product);
        }

        //images
        public void AddProductImage(int productId, string imageUrl)
        {
            imageDal.AddProductImage(productId, imageUrl);
        }
        public void DeleteProductImage(int imageId)
        {
            imageDal.DeleteProductImage(imageId);
        }

        public int GetImageIdByUrl(string imageUrl)
        {
            return imageDal.GetImageIdByUrl(imageUrl);
        }

        //algorithm for discount if product is low stock
        private void ApplyDiscountToProduct(Product product)
        {
            discountManager.ApplyDiscount(product);
        }
    }
}
