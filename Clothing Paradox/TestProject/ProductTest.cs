using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Interfaces.DALInterfaces;
using TestProject.DAL;
using BLLClassLibrary.Strategies;

namespace TestProject
{
    [TestClass]
    public class ProductTest
    {
        private ProductManager productManager;
        private FakeProductDB fakeProductDB;
        private FakeDiscountDB fakeDiscountDB;
        private DiscountManager discountManager;

        [TestInitialize]
        public void Setup()
        {
            fakeProductDB = new FakeProductDB();
            fakeDiscountDB = new FakeDiscountDB();
            var discountStrategyFactory = new DiscountStrategyFactory();
            discountManager = new DiscountManager(fakeDiscountDB, discountStrategyFactory);
            productManager = new ProductManager(fakeProductDB, discountManager);
        }

        [TestMethod]
        public void AddProduct_ShouldAddProductSuccessfully()
        {
            Product product = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now));

            bool result = productManager.AddProduct(product);

            Assert.IsTrue(result);
            Assert.AreEqual(1, fakeProductDB.GetAllProducts().Count);
            Assert.AreEqual("Sneakers", fakeProductDB.GetProductInfo(1).Name);
        }

        [TestMethod]
        public void UpdateProduct_ShouldUpdateExistingProduct()
        {
            Product product = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 10, DateOnly.FromDateTime(DateTime.Now));
            fakeProductDB.AddProduct(product);

            Product updatedProduct = new DefaultProduct("Spring Collection", 1, "Running Shoes", "Adidas", "Updated description",
                "Synthetic", "Germany", Size.L, 5, 89.99M, new List<Tag>(), new List<string>(), 10,DateOnly.FromDateTime(DateTime.Now));

            bool result = productManager.UpdateProduct(updatedProduct);

            Assert.IsTrue(result);
            Assert.AreEqual("Running Shoes", fakeProductDB.GetProductInfo(1).Name);
            Assert.AreEqual("Adidas", fakeProductDB.GetProductInfo(1).Brand);
        }

        [TestMethod]
        public void DeleteProduct_ShouldRemoveProduct()
        {
            Product product = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 2, DateOnly.FromDateTime(DateTime.Now));
            fakeProductDB.AddProduct(product);

            bool result = productManager.DeleteProduct(product);

            Assert.IsTrue(result);
            Assert.AreEqual(0, fakeProductDB.GetAllProducts().Count);
        }

        [TestMethod]
        public void GetProductInfo_ShouldReturnCorrectProduct()
        {
            Product product = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now));
            fakeProductDB.AddProduct(product);

            Product result = productManager.GetProductInfo(1);

            Assert.IsNotNull(result);
            Assert.AreEqual("Sneakers", result.Name);
        }

        [TestMethod]
        public void GetAllProducts_ShouldReturnAllProducts()
        {
            Product product1 = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 3, DateOnly.FromDateTime(DateTime.Now));
            Product product2 = new DefaultProduct("Summer Collection", 2, "Sandals", "Adidas", "Lightweight shoes",
                "Rubber", "Italy", Size.S, 20, 49.99M, new List<Tag>(), new List<string>(), 12, DateOnly.FromDateTime(DateTime.Now));

            fakeProductDB.AddProduct(product1);
            fakeProductDB.AddProduct(product2);

            List<Product> products = productManager.GetAllProducts();

            Assert.AreEqual(2, products.Count);
            Assert.AreEqual("Sandals", products[1].Name);
        }
        [TestMethod]
        public void SearchProducts_ShouldReturnMatchingProducts()
        {
            Product product1 = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now));
            Product product2 = new VintageProduct(Condition.Good, 2, "Boots", "Timberland", "Durable vintage boots",
                "Suede", "USA", Size.L, 3, 149.99M, new List<Tag>(), new List<string>(), 7, DateOnly.FromDateTime(DateTime.Now));
            fakeProductDB.AddProduct(product1);
            fakeProductDB.AddProduct(product2);

            List<Product> result = fakeProductDB.SearchProducts("Sneakers", null);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Sneakers", result[0].Name);
        }

        [TestMethod]
        public void SearchProducts_ShouldFilterByIsVintage()
        {
            Product product1 = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now));
            Product product2 = new VintageProduct(Condition.Good, 2, "Boots", "Timberland", "Durable vintage boots",
                "Suede", "USA", Size.L, 3, 149.99M, new List<Tag>(), new List<string>(), 7, DateOnly.FromDateTime(DateTime.Now));
            fakeProductDB.AddProduct(product1);
            fakeProductDB.AddProduct(product2);

            List<Product> result = fakeProductDB.SearchProducts(null, true);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Boots", result[0].Name);
        }
        [TestMethod]
        public void ProductExists_ShouldReturnTrueIfProductExists()
        {
            Product product = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now));
            fakeProductDB.AddProduct(product);

            bool exists = fakeProductDB.ProductExists("Sneakers", "Nike");

            Assert.IsTrue(exists);
        }

        [TestMethod]
        public void ProductExists_ShouldReturnFalseIfProductDoesNotExist()
        {
            Product product = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now));
            fakeProductDB.AddProduct(product);

            bool exists = fakeProductDB.ProductExists("Boots", "Adidas");

            Assert.IsFalse(exists);
        }


        [TestMethod]
        public void CountProductsBySearch_ShouldReturnCorrectCount()
        {
            Product product1 = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now));
            Product product2 = new VintageProduct(Condition.Good, 2, "Boots", "Timberland", "Durable vintage boots",
                "Suede", "USA", Size.L, 3, 149.99M, new List<Tag>(), new List<string>(), 7, DateOnly.FromDateTime(DateTime.Now));
            fakeProductDB.AddProduct(product1);
            fakeProductDB.AddProduct(product2);

            int result = fakeProductDB.CountProductsBySearch("Boots", true);

            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void GetProductImages_ShouldReturnImages()
        {
            List<string> images = fakeProductDB.GetProductImages(1);

            Assert.AreEqual(2, images.Count);
            Assert.IsTrue(images.Contains("image1.jpg"));
            Assert.IsTrue(images.Contains("image2.jpg"));
        }

        [TestMethod]
        public void AddProductImage_ShouldNotThrowException()
        {
            try
            {
                fakeProductDB.AddProductImage(1, "new_image.jpg");
                Assert.IsTrue(true);
            }
            catch
            {
                Assert.Fail("Method AddProductImage threw an exception.");
            }
        }

    }
}
