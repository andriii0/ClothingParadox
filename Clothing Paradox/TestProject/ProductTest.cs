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
        private IProductDAL fakeProductDB;
        private IProductImageDAL fakeProductImageDB;
        private IDiscountDAL fakeDiscountDB;
        private DiscountManager discountManager;
        private ProductManager productManager;

        [TestInitialize]
        public void Setup()
        {
            fakeProductDB = new FakeProductDB();
            fakeDiscountDB = new FakeDiscountDB();
            fakeProductImageDB = new FakeProductImageDB();
            var discountStrategyFactory = new DiscountStrategyPicker();
            discountManager = new DiscountManager(fakeDiscountDB, discountStrategyFactory);
            productManager = new ProductManager(fakeProductDB, fakeProductImageDB, discountManager);
        }

        [TestMethod]
        public void AddProduct_ShouldAddProductSuccessfully()
        {
            Product product = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now), null);

            bool result = productManager.AddProduct(product);

            Assert.IsTrue(result);
            Assert.AreEqual(1, fakeProductDB.GetAllProducts().Count);
            Assert.AreEqual("Sneakers", fakeProductDB.GetProductInfo(1).Name);
        }

        [TestMethod]
        public void UpdateProduct_ShouldUpdateExistingProduct()
        {
            Product product = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 10, DateOnly.FromDateTime(DateTime.Now), null);
            fakeProductDB.AddProduct(product);

            Product updatedProduct = new DefaultProduct("Spring Collection", 1, "Running Shoes", "Adidas", "Updated description",
                "Synthetic", "Germany", Size.L, 5, 89.99M, new List<Tag>(), new List<string>(), 10, DateOnly.FromDateTime(DateTime.Now), null);

            bool result = productManager.UpdateProduct(updatedProduct);

            Assert.IsTrue(result);
            Assert.AreEqual("Running Shoes", fakeProductDB.GetProductInfo(1).Name);
            Assert.AreEqual("Adidas", fakeProductDB.GetProductInfo(1).Brand);
        }

        [TestMethod]
        public void DeleteProduct_ShouldRemoveProduct()
        {
            Product product = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 2, DateOnly.FromDateTime(DateTime.Now), null);
            fakeProductDB.AddProduct(product);

            bool result = productManager.DeleteProduct(product);

            Assert.IsTrue(result);
            Assert.AreEqual(0, fakeProductDB.GetAllProducts().Count);
        }

        [TestMethod]
        public void GetProductInfo_ShouldReturnCorrectProduct()
        {
            Product product = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now), null);
            fakeProductDB.AddProduct(product);

            Product result = productManager.GetProductInfo(1);

            Assert.IsNotNull(result);
            Assert.AreEqual("Sneakers", result.Name);
        }

        [TestMethod]
        public void GetAllProducts_ShouldReturnAllProducts()
        {
            Product product1 = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 3, DateOnly.FromDateTime(DateTime.Now), null);
            Product product2 = new DefaultProduct("Summer Collection", 2, "Sandals", "Adidas", "Lightweight shoes",
                "Rubber", "Italy", Size.S, 20, 49.99M, new List<Tag>(), new List<string>(), 12, DateOnly.FromDateTime(DateTime.Now), null);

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
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now), null);
            Product product2 = new VintageProduct(Condition.Good, 2, "Boots", "Timberland", "Durable vintage boots",
                "Suede", "USA", Size.L, 3, 149.99M, new List<Tag>(), new List<string>(), 7, DateOnly.FromDateTime(DateTime.Now), null);
            fakeProductDB.AddProduct(product1);
            fakeProductDB.AddProduct(product2);

            List<Product> result = fakeProductDB.SearchProductsPaged("Sneakers", null, 0, 10);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Sneakers", result[0].Name);
        }

        [TestMethod]
        public void SearchProducts_ShouldFilterByIsVintage()
        {
            Product product1 = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now), null);
            Product product2 = new VintageProduct(Condition.Good, 2, "Boots", "Timberland", "Durable vintage boots",
                "Suede", "USA", Size.L, 3, 149.99M, new List<Tag>(), new List<string>(), 7, DateOnly.FromDateTime(DateTime.Now), null);
            fakeProductDB.AddProduct(product1);
            fakeProductDB.AddProduct(product2);

            List<Product> result = fakeProductDB.SearchProductsPaged(null, true, 0, 10);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Boots", result[0].Name);
        }

        [TestMethod]
        public void ProductExists_ShouldReturnTrueIfProductExists()
        {
            Product product = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now), null);
            fakeProductDB.AddProduct(product);

            bool exists = fakeProductDB.ProductExists("Sneakers", "Nike");

            Assert.IsTrue(exists);
        }

        [TestMethod]
        public void ProductExists_ShouldReturnFalseIfProductDoesNotExist()
        {
            Product product = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now), null);
            fakeProductDB.AddProduct(product);

            bool exists = fakeProductDB.ProductExists("Boots", "Adidas");

            Assert.IsFalse(exists);
        }

        [TestMethod]
        public void CountProductsBySearch_ShouldReturnCorrectCount()
        {
            Product product1 = new DefaultProduct("Spring Collection", 1, "Sneakers", "Nike", "Comfortable shoes",
                "Leather", "USA", Size.M, 10, 99.99M, new List<Tag>(), new List<string>(), 5, DateOnly.FromDateTime(DateTime.Now), null);
            Product product2 = new VintageProduct(Condition.Good, 2, "Boots", "Timberland", "Durable vintage boots",
                "Suede", "USA", Size.L, 3, 149.99M, new List<Tag>(), new List<string>(), 7, DateOnly.FromDateTime(DateTime.Now), null);
            fakeProductDB.AddProduct(product1);
            fakeProductDB.AddProduct(product2);

            int result = fakeProductDB.CountProductsBySearch("Boots", true);

            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void GetProductImages_ShouldReturnImages()
        {
            fakeProductImageDB.AddProductImage(1, "image1.jpg");
            fakeProductImageDB.AddProductImage(1, "image2.jpg");

            List<string> images = fakeProductImageDB.GetProductImages(1);

            Assert.AreEqual(2, images.Count);
            Assert.IsTrue(images.Contains("image1.jpg"));
            Assert.IsTrue(images.Contains("image2.jpg"));
        }


        [TestMethod]
        public void AddProductImage_ShouldNotThrowException()
        {
            try
            {
                fakeProductImageDB.AddProductImage(1, "new_image.jpg");
                Assert.IsTrue(true);
            }
            catch
            {
                Assert.Fail("Method AddProductImage threw an exception.");
            }
        }
        [TestMethod]
        public void DefaultProduct_GetRecommendedPrice_ShouldReturnIncreasedPriceForNewProduct()
        {
            Product defaultProduct = new DefaultProduct(
                "Spring Collection",
                1,
                "Sneakers",
                "Nike",
                "Comfortable shoes",
                "Leather",
                "USA",
                Size.M,
                10,
                100.00M,
                new List<Tag>(),
                new List<string>(),
                5,
                DateOnly.FromDateTime(DateTime.Now.AddDays(-10)), // Released 10 days ago
                null
            );

            decimal recommendedPrice = defaultProduct.GetRecommendedPrice();

            Assert.AreEqual(110.00M, recommendedPrice); // 10% increase
        }

        [TestMethod]
        public void VintageProduct_GetRecommendedPrice_ShouldReturnCorrectPriceBasedOnConditionAndAge()
        {
            Product vintageProduct = new VintageProduct(
                Condition.Good,
                2,
                "Boots",
                "Timberland",
                "Durable vintage boots",
                "Suede",
                "USA",
                Size.L,
                3,
                150.00M,
                new List<Tag>(),
                new List<string>(),
                7,
                DateOnly.FromDateTime(DateTime.Now.AddYears(-5)), // Released 5 years ago
                null
            );

            decimal recommendedPrice = vintageProduct.GetRecommendedPrice();

            decimal expectedPrice = 150.00M * (1 + (0.03m * 5)); // 3% per year for 5 years
            Assert.AreEqual(expectedPrice, recommendedPrice);
        }

    }
}
