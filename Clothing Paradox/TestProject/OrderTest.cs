using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;
using BLLClassLibrary.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Interfaces.DALInterfaces;
using TestProject.DAL;

namespace TestProject
{
    [TestClass]
    public class OrderTest
    {
        private IOrderDAL fakeOrderDB;
        private IProductDAL fakeProductDB;
        private OrderManager orderManager;

        [TestInitialize]
        public void Setup()
        {
            this.fakeProductDB = new FakeProductDB();
            this.fakeOrderDB = new FakeOrderDB(fakeProductDB);

            IDiscountDAL fakeDiscountDB = new FakeDiscountDB();
            DiscountStrategyPicker discountStrategyFactory = new DiscountStrategyPicker();
            DiscountManager discountManager = new DiscountManager(fakeDiscountDB, discountStrategyFactory);
            this.orderManager = new OrderManager(fakeOrderDB, discountManager);
        }

        [TestMethod]
        public void AddOrder_WithValidOrderAndNoDiscount_ReturnsTrueAndAddsOrder()
        {
            Dictionary<Product, int> products = new Dictionary<Product, int>
            {
                { new DefaultProduct("Collection1", 1, "Product1", "BrandA", "DescriptionA", "MaterialA", "CountryA",
                    Size.M, 100, 10m, new List<Tag>(), null, 0, null, null), 2 },
                { new VintageProduct(Condition.Good, 2, "Product2", "BrandB", "DescriptionB", "MaterialB", "CountryB",
                    Size.L, 50, 20m, new List<Tag>(), null, 0, null, null), 1 }
            };

            Order order = CreateTestOrder(0, 1, products);
            User user = CreateTestUser(1);

            bool result = orderManager.AddOrder(order, user);

            Assert.IsTrue(result, "AddOrder should return true for a valid order.");
            Assert.AreEqual(1, fakeOrderDB.GetAllOrders().Count, "Order should be added to the database.");
        }

        [TestMethod]
        public void AddOrder_WithInvalidUser_ReturnsFalse()
        {
            Dictionary<Product, int> products = new Dictionary<Product, int>
            {
                { new DefaultProduct("Collection1", 1, "Product1", "BrandA", "DescriptionA", "MaterialA", "CountryA",
                    Size.M, 100, 10m, new List<Tag>(), null, 0, null, null), 2 }
            };

            Order order = CreateTestOrder(0, 1, products);

            bool result = orderManager.AddOrder(order, null);

            Assert.IsFalse(result, "AddOrder should return false if the user is invalid.");
        }
        [TestMethod]
        public void AddOrder_WithNegativeTotalAmount_ReturnsFalse()
        {
            Dictionary<Product, int> products = new Dictionary<Product, int>
            {
                { new DefaultProduct("Collection1", 1, "Product1", "BrandA", "DescriptionA", "MaterialA", "CountryA",
                    Size.M, 100, -10m, new List<Tag>(), null, 0, null, null), 2 }
            };

            Order order = CreateTestOrder(0, 1, products);
            User user = CreateTestUser(1);

            bool result = orderManager.AddOrder(order, user);

            Assert.IsFalse(result, "AddOrder should return false if the total amount is negative.");
        }

        [TestMethod]
        public void AddOrder_WithEmptyProductList_ReturnsFalse()
        {
            Dictionary<Product, int> products = new Dictionary<Product, int>(); 
            Order order = CreateTestOrder(0, 1, products);
            User user = CreateTestUser(1);

            bool result = orderManager.AddOrder(order, user);

            Assert.IsFalse(result, "AddOrder should return false for an order with no products.");
        }

        [TestMethod]
        public void GetOrderInfo_WithValidOrderId_ReturnsCorrectOrder()
        {
            Dictionary<Product, int> products = new Dictionary<Product, int>
            {
                { new DefaultProduct("Collection1", 1, "Product1", "BrandA", "DescriptionA", "MaterialA", "CountryA",
                    Size.M, 100, 10m, new List<Tag>(), null, 0, null, null), 2 }
            };

            Order order = CreateTestOrder(1, 1, products);
            User user = CreateTestUser(1);

            fakeOrderDB.AddOrder(order, user);

            Order result = orderManager.GetOrderInfo(1);

            Assert.IsNotNull(result, "GetOrderInfo should return a valid order.");
            Assert.AreEqual(order.TotalAmount, result.TotalAmount, "TotalAmount should match the expected value.");
        }
        [TestMethod]
        public void GetOrderInfo_WithMultipleOrders_ReturnsCorrectOrder()
        {
            Dictionary<Product, int> products1 = new Dictionary<Product, int>
            {
                { new DefaultProduct("Collection1", 1, "Product1", "BrandA", "DescriptionA", "MaterialA", "CountryA",
                    Size.M, 100, 10m, new List<Tag>(), null, 0, null, null), 2 }
            };

            Dictionary<Product, int> products2 = new Dictionary<Product, int>
            {
                { new VintageProduct(Condition.Good, 2, "Product2", "BrandB", "DescriptionB", "MaterialB", "CountryB",
                    Size.L, 50, 20m, new List<Tag>(), null, 0, null, null), 1 }
            };

            Order order1 = CreateTestOrder(1, 1, products1);
            Order order2 = CreateTestOrder(2, 1, products2);
            User user = CreateTestUser(1);

            fakeOrderDB.AddOrder(order1, user);
            fakeOrderDB.AddOrder(order2, user);

            Order result = orderManager.GetOrderInfo(2);

            Assert.IsNotNull(result, "GetOrderInfo should return a valid order.");
            Assert.AreEqual(order2.TotalAmount, result.TotalAmount, "GetOrderInfo should return the correct order.");
        }

        [TestMethod]
        public void GetOrderInfo_WithInvalidOrderId_ReturnsNull()
        {
            Order result = orderManager.GetOrderInfo(-1);

            Assert.IsNull(result, "GetOrderInfo should return null for an invalid order ID.");
        }

        [TestMethod]
        public void DeleteOrder_WithValidOrder_ReturnsTrueAndRemovesOrder()
        {
            Order order = CreateTestOrder(1, 1, new Dictionary<Product, int>());
            User user = CreateTestUser(1);

            fakeOrderDB.AddOrder(order, user);

            bool result = orderManager.DeleteOrder(order);

            Assert.IsTrue(result, "DeleteOrder should return true for a valid order.");
            Assert.AreEqual(0, fakeOrderDB.GetAllOrders().Count, "Order should be removed from the database.");
        }

        [TestMethod]
        public void DeleteOrder_WithNonExistingOrder_ReturnsFalse()
        {
            Order order = CreateTestOrder(999, 1, new Dictionary<Product, int>());

            bool result = orderManager.DeleteOrder(order);

            Assert.IsFalse(result, "DeleteOrder should return false for a non-existing order.");
        }

        [TestMethod]
        public void GetUserOrders_WithValidUserId_ReturnsCorrectOrders()
        {
            int userId = 1;
            List<Order> orders = new List<Order>
            {
                CreateTestOrder(1, userId, new Dictionary<Product, int>()),
                CreateTestOrder(2, userId, new Dictionary<Product, int>())
            };

            User user = CreateTestUser(1);


            foreach (var order in orders)
            {
                fakeOrderDB.AddOrder(order, user);
            }

            List<Order> result = orderManager.GetUserOrders(userId);

            Assert.AreEqual(2, result.Count, "GetUserOrders should return the correct number of orders.");
        }

        [TestMethod]
        public void GetUserOrders_WithNoOrders_ReturnsEmptyList()
        {
            int userId = 9999; 
            List<Order> result = orderManager.GetUserOrders(userId);

            Assert.AreEqual(0, result.Count, "GetUserOrders should return an empty list for a user with no orders.");
        }

        [TestMethod]
        public void UpdateOrder_WithValidOrder_UpdatesOrderCorrectly()
        {
            Order order = CreateTestOrder(1, 1, new Dictionary<Product, int>());
            User user = CreateTestUser(1);

            fakeOrderDB.AddOrder(order, user);

            order.TotalAmount = 150;
            bool result = orderManager.UpdateOrder(order);

            Assert.IsTrue(result, "UpdateOrder should return true for a valid order.");
            Assert.AreEqual(150, fakeOrderDB.GetOrderInfo(1).TotalAmount, "TotalAmount should be updated.");
        }

        [TestMethod]
        public void UpdateOrder_WithNonExistingOrder_ReturnsFalse()
        {
            Order order = CreateTestOrder(9999, 9999, new Dictionary<Product, int>());
            order.TotalAmount = 200;

            bool result = orderManager.UpdateOrder(order);

            Assert.IsFalse(result, "UpdateOrder should return false for a non-existing order.");
        }

        private Order CreateTestOrder(int orderId, int customerId, Dictionary<Product, int> products)
        {
            return new Order(
                orderId: orderId,
                customerId: customerId,
                creationDate: null,
                orderStatus: OrderStatus.New,
                products: products,
                totalAmount: products.Sum(p => p.Key.Price * p.Value),
                address: "123 Test St",
                city: "Test City",
                country: "Test Country",
                postalCode: "12345"
            );
        }

        private User CreateTestUser(int userId)
        {
            return new User(
                id: userId,
                name: "Test User",
                dateOfBirth: new DateOnly(1990, 1, 1),
                phoneNumber: "1234567890",
                email: "test@example.com",
                address: "123 Test St",
                city: "Eindhoven",
                country: "Netherlands",
                postalCode: "5612",
                passwordHash: "hashedpassword",
                passwordSalt: "passwordsalt",
                orders: new List<Order>(),
                role: Role.Customer
            );
        }
    }
}