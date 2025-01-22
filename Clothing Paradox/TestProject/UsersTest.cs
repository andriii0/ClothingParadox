using Microsoft.VisualStudio.TestTools.UnitTesting;
using BLLClassLibrary.Managers;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using BLLClassLibrary.Enums;
using TestProject.DAL;

namespace TestProject
{
    [TestClass]
    public class UserManagerTests
    {
        private IUserDAL fakeUserDB;
        private UserManager userManager;

        [TestInitialize]
        public void Setup()
        {
            fakeUserDB = new FakeUserDB();
            userManager = new UserManager(fakeUserDB);
        }

        [TestMethod]
        public void AddUser_ValidUser_ReturnsTrue()
        {
            var user = new User(
                id: 0,
                name: "Test User",
                dateOfBirth: new DateOnly(1990, 1, 1),
                phoneNumber: "1234567890",
                email: "test@example.com",
                address: "Test Address",
                city: "Test City",
                country: "Test Country",
                postalCode: "12345",
                passwordHash: "",
                passwordSalt: "",
                orders: new List<Order>(),
                role: Role.Customer
            );
            string password = "securepassword";

            bool result = userManager.AddUser(user, password);

            Assert.IsTrue(result, "Expected AddUser to return true for a valid user.");
            Assert.IsNotNull(user.PasswordHash, "PasswordHash should not be null after adding a user.");
            Assert.AreEqual(1, fakeUserDB.GetAllUsers().Count, "User should be added to the list.");
        }

        [TestMethod]
        public void AddUser_DuplicateEmail_ReturnsFalse()
        {
            var user1 = new User(
                id: 0,
                name: "Test User",
                dateOfBirth: new DateOnly(1990, 1, 1),
                phoneNumber: "12345",
                email: "duplicate@example.com",
                address: "Test Address",
                city: "Test City",
                country: "Test Country",
                postalCode: "12345",
                passwordHash: "",
                passwordSalt: "",
                orders: new List<Order>(),
                role: Role.Customer
            );
            var user2 = new User(
                id: 0,
                name: "Another User",
                dateOfBirth: new DateOnly(1991, 2, 1),
                phoneNumber: "12345",
                email: "duplicate@example.com",
                address: "Another Address",
                city: "Another City",
                country: "Another Country",
                postalCode: "54321",
                passwordHash: "",
                passwordSalt: "",
                orders: new List<Order>(),
                role: Role.Customer
            );

            string password = "securepassword";
            userManager.AddUser(user1, password);

            bool result = userManager.AddUser(user2, password);

            Assert.IsFalse(result, "Expected AddUser to return false for a duplicate email.");
        }

        [TestMethod]
        public void ValidateEmail_ValidEmail_ReturnsTrue()
        {
            string email = "valid.email@example.com";

            bool result = userManager.ValidateEmail(email);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidateEmail_InvalidEmail_ThrowsException()
        {
            string email = "invalid-email";

            Assert.ThrowsException<InvalidOperationException>(() => { userManager.ValidateEmail(email); },
                "Expected ValidateEmail to throw InvalidOperationException for an invalid email.");
        }

        [TestMethod]
        public void GetUserInfo_ValidId_ReturnsUser()
        {
            var user = new User(
                id: 1,
                name: "Test User",
                dateOfBirth: new DateOnly(1990, 1, 1),
                phoneNumber: "1234567890",
                email: "test@example.com",
                address: "Test Address",
                city: "Test City",
                country: "Test Country",
                postalCode: "12345",
                passwordHash: "hashedPassword",
                passwordSalt: "passwordSalt",
                orders: new List<Order>(),
                role: Role.Customer
            );
            fakeUserDB.AddUser(user);

            User result = userManager.GetUserInfo(1);

            Assert.IsNotNull(result);
            Assert.AreEqual(user.Email, result.Email);
        }

        [TestMethod]
        public void DeleteUser_ExistingUser_ReturnsTrue()
        {
            var user = new User(
                id: 1,
                name: "Test User",
                dateOfBirth: new DateOnly(1990, 1, 1),
                phoneNumber: "1234567890",
                email: "test@example.com",
                address: "Test Address",
                city: "Test City",
                country: "Test Country",
                postalCode: "12345",
                passwordHash: "hashedPassword",
                passwordSalt: "passwordSalt",
                orders: new List<Order>(),
                role: Role.Customer
            );
            fakeUserDB.AddUser(user);

            bool result = userManager.DeleteUser(user);

            Assert.IsTrue(result, "Expected DeleteUser to return true for an existing user.");
            Assert.AreEqual(0, fakeUserDB.GetAllUsers().Count, "User should be removed from the list.");
        }

        [TestMethod]
        public void DeleteUser_NonExistingUser_ReturnsFalse()
        {
            var user = new User(
                id: 999,
                name: "Nonexistent User",
                dateOfBirth: new DateOnly(1990, 1, 1),
                phoneNumber: "0000000000",
                email: "nonexistent@example.com",
                address: "Unknown Address",
                city: "Unknown City",
                country: "Unknown Country",
                postalCode: "00000",
                passwordHash: "",
                passwordSalt: "",
                orders: new List<Order>(),
                role: Role.Customer
            );

            bool result = userManager.DeleteUser(user);

            Assert.IsFalse(result, "Expected DeleteUser to return false for a non-existing user.");
        }
    }
}
