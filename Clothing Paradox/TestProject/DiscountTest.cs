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
    public class DiscountManagerTests
    {
        private IDiscountDAL fakeDiscountDB;
        private DiscountManager discountManager;

        [TestInitialize]
        public void Setup()
        {
            fakeDiscountDB = new FakeDiscountDB();
            DiscountStrategyPicker discountStrategyPicker = new DiscountStrategyPicker();
            discountManager = new DiscountManager(fakeDiscountDB, discountStrategyPicker);
        }
        [TestMethod]
        public void CreateDiscount_AddsNewDiscountSuccessfully()
        {
            Discount newDiscount = new Discount(0, "New Year Discount", 15, true, 1);

            bool result = fakeDiscountDB.CreateDiscount(newDiscount);

            Assert.IsTrue(result, "Expected the discount to be created successfully.");
            Discount createdDiscount = fakeDiscountDB.GetDiscountById(newDiscount.Id);
            Assert.IsNotNull(createdDiscount, "Expected the created discount to be retrieved.");
            Assert.AreEqual("New Year Discount", createdDiscount.Name, "Expected the discount name to match.");
            Assert.AreEqual(15, createdDiscount.Value, "Expected the discount value to match.");
            Assert.AreEqual(true, createdDiscount.IsPercentage, "Expected the discount type to match.");
            Assert.AreEqual(1, createdDiscount.ProductId, "Expected the product ID to match.");
        }
        [TestMethod]
        public void CreateDiscount_FailsToAddDuplicateProductDiscount()
        {
            Discount discount1 = new Discount(1, "New Year Discount", 15, true, 1);
            bool firstResult = fakeDiscountDB.CreateDiscount(discount1);

            Discount discount2 = new Discount(2, "Spring Discount", 10, false, 1);
            bool secondResult = fakeDiscountDB.CreateDiscount(discount2);

            Assert.IsTrue(firstResult, "Expected the first discount creation to succeed.");

            Assert.IsFalse(secondResult, "Expected the second discount creation to fail due to duplicate ProductId.");

            var existingDiscount = fakeDiscountDB.GetDiscountById(discount1.Id);
            Assert.IsNotNull(existingDiscount, "The original discount should still exist.");
            Assert.AreEqual(discount1.Name, existingDiscount.Name, "Expected the original discount to remain unchanged.");
        }


        [TestMethod]
        public void UpdateDiscount_UpdatesExistingDiscount()
        {
            Discount discount = new Discount(1, "Initial Discount", 10, true, 1);
            fakeDiscountDB.CreateDiscount(discount);

            Discount updatedDiscount = new Discount(1, "Updated Discount", 20, false, 1);

            bool result = discountManager.UpdateDiscount(updatedDiscount);

            Assert.IsTrue(result, "Expected the discount to be updated successfully.");
            Discount fetchedDiscount = fakeDiscountDB.GetDiscountById(1);
            Assert.AreEqual("Updated Discount", fetchedDiscount.Name, "Expected the discount name to be updated.");
            Assert.AreEqual(20, fetchedDiscount.Value, "Expected the discount value to be updated.");
            Assert.AreEqual(false, fetchedDiscount.IsPercentage, "Expected the discount type to be updated.");
        }

        [TestMethod]
        public void UpdateDiscount_FailsToUpdateNonExistentDiscount()
        {
            Discount updatedDiscount = new Discount(999, "Non-existent Discount", 20, false, 1);

            bool result = discountManager.UpdateDiscount(updatedDiscount);

            Assert.IsFalse(result, "Expected the update to fail for a non-existent discount.");
            var fetchedDiscount = fakeDiscountDB.GetDiscountById(999);
            Assert.IsNull(fetchedDiscount, "Expected no discount to exist with the specified ID.");
        }

        [TestMethod]
        public void DeleteDiscount_DeletesDiscountSuccessfully()
        {
            Discount discount = new Discount(1, "Discount to Delete", 10, true, 1);
            fakeDiscountDB.CreateDiscount(discount);

            bool result = discountManager.DeleteDiscount(1);

            Assert.IsTrue(result, "Expected the discount to be deleted successfully.");
            Discount fetchedDiscount = fakeDiscountDB.GetDiscountById(1);
            Assert.IsNull(fetchedDiscount, "Expected no discount to exist after deletion.");
        }

        [TestMethod]
        public void DeleteDiscount_FailsToDeleteNonExistentDiscount()
        {
            bool result = discountManager.DeleteDiscount(999);

            Assert.IsFalse(result, "Expected the deletion to fail for a non-existent discount.");
            var fetchedDiscount = fakeDiscountDB.GetDiscountById(999);
            Assert.IsNull(fetchedDiscount, "Expected no discount to exist with the specified ID.");
        }

        [TestMethod]
        public void GetDiscountById_ReturnsCorrectDiscount()
        {
            Discount discount = new Discount(1, "Test Discount", 15, false, 1);
            fakeDiscountDB.CreateDiscount(discount);

            Discount fetchedDiscount = discountManager.GetDiscountById(1);

            Assert.IsNotNull(fetchedDiscount, "Expected to fetch the discount by ID.");
            Assert.AreEqual("Test Discount", fetchedDiscount.Name, "Expected the correct discount name.");
            Assert.AreEqual(15, fetchedDiscount.Value, "Expected the correct discount value.");
            Assert.AreEqual(false, fetchedDiscount.IsPercentage, "Expected the correct discount type.");
        }

        [TestMethod]
        public void GetDiscountById_ReturnsNullForInvalidId()
        {
            Discount fetchedDiscount = discountManager.GetDiscountById(999);

            Assert.IsNull(fetchedDiscount, "Expected no discount to be fetched for an invalid ID.");
        }

        [TestMethod]
        public void GetAllDiscounts_ReturnsAllDiscounts()
        {
            Discount discount1 = new Discount(1, "Discount 1", 10, true, 1);
            Discount discount2 = new Discount(2, "Discount 2", 15, false, 2);
            fakeDiscountDB.CreateDiscount(discount1);
            fakeDiscountDB.CreateDiscount(discount2);

            List<Discount> discounts = discountManager.GetAllDiscounts();

            Assert.AreEqual(2, discounts.Count, "Expected to fetch all created discounts.");
            Assert.IsTrue(discounts.Any(d => d.Name == "Discount 1"), "Expected 'Discount 1' to be in the list.");
            Assert.IsTrue(discounts.Any(d => d.Name == "Discount 2"), "Expected 'Discount 2' to be in the list.");
        }
        [TestMethod]
        public void GetAllDiscounts_ReturnsEmptyListWhenNoDiscountsExist()
        {
            fakeDiscountDB = new FakeDiscountDB();
            discountManager = new DiscountManager(fakeDiscountDB, new DiscountStrategyPicker());

            List<Discount> discounts = discountManager.GetAllDiscounts();

            Assert.AreEqual(0, discounts.Count, "Expected an empty list of discounts.");
        }
        [TestMethod]
        public void ApplyDiscount_LowStockDiscountForVintageProduct_CreatesDiscount()
        {
            Product product = new VintageProduct(
                Condition.Perfect,
                1,
                "Vintage Lamp",
                "RetroBrand",
                "A beautiful vintage lamp",
                "Metal",
                "USA",
                Size.M,
                3,
                200,
                new List<Tag>(),
                null,
                10,
                new DateOnly(1980, 5, 1),
                null
            );

            discountManager.ApplyDiscount(product);

            Discount discount = fakeDiscountDB.GetDiscountByProductId(product.Id);
            Assert.IsNotNull(discount, "Expected a low stock discount to be created.");
            Assert.AreEqual("Low Stock Discount", discount.Name, "Expected discount name to be 'Low Stock Discount'.");
        }

        [TestMethod]
        public void ApplyDiscount_LowStockDiscountForVintageProduct_NoDiscountCreated()
        {
            Product product = new VintageProduct(
                Condition.Perfect,
                1,
                "Vintage Lamp",
                "RetroBrand",
                "A beautiful vintage lamp",
                "Metal",
                "USA",
                Size.M,
                20,
                200,
                new List<Tag>(),
                null,
                10,
                new DateOnly(1980, 5, 1),
                null
            );

            discountManager.ApplyDiscount(product);

            Discount discount = fakeDiscountDB.GetDiscountByProductId(product.Id);
            Assert.IsNull(discount, "Expected no low stock discount to be created for a product with sufficient stock.");
        }


        [TestMethod]
        public void ApplyDiscount_LowPopularityDiscountForDefaultProduct_CreatesDiscount()
        {
            Product product = new DefaultProduct(
                "Summer Collection",
                2,
                "Casual Shirt",
                "ModernBrand",
                "A stylish casual shirt",
                "Cotton",
                "India",
                Size.L,
                20,
                50,
                new List<Tag>(),
                null,
                3,
                new DateOnly(2023, 11, 15),
                null
            );

            discountManager.ApplyDiscount(product);

            Discount discount = fakeDiscountDB.GetDiscountByProductId(product.Id);
            Assert.IsNotNull(discount, "Expected a low popularity discount to be created.");
            Assert.AreEqual("Low Popularity Discount", discount.Name, "Expected discount name to be 'Low Popularity Discount'.");
        }
        [TestMethod]
        public void ApplyDiscount_LowPopularityDiscountForDefaultProduct_NoDiscountCreated()
        {
            Product product = new DefaultProduct(
                "Summer Collection",
                2,
                "Casual Shirt",
                "ModernBrand",
                "A stylish casual shirt",
                "Cotton",
                "India",
                Size.L,
                20,
                50,
                new List<Tag>(),
                null,
                30,
                new DateOnly(2023, 11, 15),
                null
            );

            discountManager.ApplyDiscount(product);

            Discount discount = fakeDiscountDB.GetDiscountByProductId(product.Id);
            Assert.IsNull(discount, "Expected no low popularity discount to be created for a popular product.");
        }


        [TestMethod]
        public void ApplyDiscount_HolidayDiscountForVintageProduct_CreatesDiscount()
        {
            Product product = new VintageProduct(
                Condition.Good,
                3,
                "Vintage Clock",
                "ClassicBrand",
                "A classic vintage clock",
                "Wood",
                "Germany",
                Size.S,
                15,
                300,
                new List<Tag>(),
                null,
                8,
                new DateOnly(1950, 1, 1),
                null
            );

            DateTime today = DateTime.Now;
            if (today.Month == 12 && today.Day >= 25 || today.Month == 1 && today.Day <= 5)
            {
                discountManager.ApplyDiscount(product);

                Discount discount = fakeDiscountDB.GetDiscountByProductId(product.Id);
                Assert.IsNotNull(discount, "Expected a holiday discount to be created during the holiday period.");
                Assert.AreEqual("New Year Discount", discount.Name, "Expected discount name to be 'New Year Discount'.");
            }
        }

        [TestMethod]
        public void ApplyDiscount_HolidayDiscountForVintageProduct_NoDiscountCreated()
        {
            Product product = new VintageProduct(
                Condition.Good,
                3,
                "Vintage Clock",
                "ClassicBrand",
                "A classic vintage clock",
                "Wood",
                "Germany",
                Size.S,
                15,
                300,
                new List<Tag>(),
                null,
                8,
                new DateOnly(1950, 1, 1),
                null
            );

            DateTime today = DateTime.Now;
            if (today.Month == 12 && today.Day >= 25 || today.Month == 1 && today.Day <= 5) //creates no discount since christmas is gone
            {
                discountManager.ApplyDiscount(product);

                Discount discount = fakeDiscountDB.GetDiscountByProductId(product.Id);
                Assert.IsNull(discount, "Expected no holiday discount to be created outside the holiday period.");
            }
        }

        [TestMethod]
        public void ApplyDiscount_ExistingDiscount_NoNewDiscountCreated()
        {
            Discount existingDiscount = new Discount(0, "Existing Discount", 5, true, 1);

            fakeDiscountDB.CreateDiscount(existingDiscount);

            Product product = new VintageProduct(
                Condition.Perfect,
                1,
                "Vintage Lamp",
                "RetroBrand",
                "A beautiful vintage lamp",
                "Metal",
                "USA",
                Size.M,
                3,
                200,
                new List<Tag>(),
                null,
                10,
                new DateOnly(1980, 5, 1),
                existingDiscount
            );

            discountManager.ApplyDiscount(product);

            Discount discount = fakeDiscountDB.GetDiscountByProductId(product.Id);
            Assert.IsNotNull(discount, "Expected existing discount to remain unchanged.");
            Assert.AreEqual("Existing Discount", discount.Name, "Expected the existing discount to remain and no new discount to be created.");
            Assert.AreEqual(true, discount.IsPercentage, "Expected the discount to remain as a percentage-based discount.");
        }


        [TestMethod]
        public void RemoveInvalidDiscounts_RemovesLowStockDiscountForVintageProduct()
        {
            Product product = new VintageProduct(
                Condition.Bad,
                4,
                "Vintage Chair",
                "AntiqueBrand",
                "A sturdy vintage chair",
                "Wood",
                "Italy",
                Size.L,
                12,
                150,
                new List<Tag>(),
                null,
                15,
                new DateOnly(1975, 3, 25),
                null
            );

            Discount discount = new Discount(0, "Low Stock Discount", 10, true, product.Id);
            discountManager.CreateDiscount(discount);

            product.AmountInStock = 20; 
            discountManager.RemoveInvalidDiscounts(product);

            Discount result = fakeDiscountDB.GetDiscountByProductId(product.Id);
            Assert.IsNull(result, "Expected low stock discount to be removed when stock is sufficient.");
        }
        [TestMethod]
        public void RemoveInvalidDiscounts_LowStockDiscountForVintageProduct_NotRemoved()
        {
            Product product = new VintageProduct(
                Condition.Bad,
                4,
                "Vintage Chair",
                "AntiqueBrand",
                "A sturdy vintage chair",
                "Wood",
                "Italy",
                Size.L,
                12,
                150,
                new List<Tag>(),
                null,
                15,
                new DateOnly(1975, 3, 25),
                null
            );

            Discount discount = new Discount(0, "Low Stock Discount", 10, true, product.Id);
            discountManager.CreateDiscount(discount);

            product.AmountInStock = 5;
            discountManager.RemoveInvalidDiscounts(product);

            Discount result = fakeDiscountDB.GetDiscountByProductId(product.Id);
            Assert.IsNotNull(result, "Expected low stock discount to not be removed when stock remains low.");
        }

    }
}
