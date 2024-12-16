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
        private FakeUserDB fakeUserDB;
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
                passwordHash: "",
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
        public void ValidateEmail_ValidEmail_ReturnsTrue()
        {
            string email = "valid.email@example.com";

            bool result = userManager.ValidateEmail(email);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidateEmail_InvalidEmail_ReturnsFalse()
        {
            string email = "invalid-email";

            bool result = userManager.ValidateEmail(email);

            Assert.IsFalse(result);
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
                passwordHash: "hashedPassword",
                orders: new List<Order>(),
                role: Role.Customer
            );
            fakeUserDB.AddUser(user);

            User result = userManager.GetUserInfo(1);

            Assert.IsNotNull(result);
            Assert.AreEqual(user.Email, result.Email);
        }

        [TestMethod]
        public void CheckPassword_ValidPassword_ReturnsTrue()
        {
            var user = new User(
                id: 1,
                name: "Test User",
                dateOfBirth: new DateOnly(1990, 1, 1),
                phoneNumber: "1234567890",
                email: "test@example.com",
                address: "Test Address",
                passwordHash: Convert.ToBase64String(SHA256.Create()
                    .ComputeHash(Encoding.UTF8.GetBytes("securepassword"))),
                orders: new List<Order>(),
                role: Role.Customer
            );
            fakeUserDB.AddUser(user);

            bool result = userManager.GetUserInfoByEmail(user.Email, "securepassword") != null;

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void CheckPassword_InvalidPassword_ReturnsFalse()
        {
            var user = new User(
                id: 1,
                name: "Test User",
                dateOfBirth: new DateOnly(1990, 1, 1),
                phoneNumber: "1234567890",
                email: "test@example.com",
                address: "Test Address",
                passwordHash: Convert.ToBase64String(SHA256.Create()
                    .ComputeHash(Encoding.UTF8.GetBytes("securepassword"))),
                orders: new List<Order>(),
                role: Role.Customer
            );
            fakeUserDB.AddUser(user);

            bool result = userManager.GetUserInfoByEmail(user.Email, "wrongpassword") == null;

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void GetAllUsers_ReturnsListOfUsers()
        {
            var users = new List<User>
            {
                new User(
                    id: 1,
                    name: "User One",
                    dateOfBirth: new DateOnly(1991, 2, 3),
                    phoneNumber: "2345678901",
                    email: "user1@example.com",
                    address: "Address 1",
                    passwordHash: "hashedpassword1",
                    orders: new List<Order>(),
                    role: Role.Customer
                ),
                new User(
                    id: 2,
                    name: "User Two",
                    dateOfBirth: new DateOnly(1992, 4, 5),
                    phoneNumber: "3456789012",
                    email: "user2@example.com",
                    address: "Address 2",
                    passwordHash: "hashedpassword2",
                    orders: new List<Order>(),
                    role: Role.SalesManager
                )
            };
            foreach (var user in users)
                fakeUserDB.AddUser(user);

            List<User> result = userManager.GetAllUsers();

            Assert.AreEqual(2, result.Count, "Expected two users in the result.");
        }

        [TestMethod]
        public void CheckIfUserExists_ExistingUser_ReturnsTrue()
        {
            var user = new User(
                id: 1,
                name: "Test User",
                dateOfBirth: new DateOnly(1990, 1, 1),
                phoneNumber: "1234567890",
                email: "test@example.com",
                address: "Test Address",
                passwordHash: "hashedPassword",
                orders: new List<Order>(),
                role: Role.Customer
            );
            fakeUserDB.AddUser(user);

            bool result = userManager.CheckIfUserExists("test@example.com");

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void CheckIfUserExists_NonExistingUser_ReturnsFalse()
        {
            bool result = userManager.CheckIfUserExists("nonexistent@example.com");

            Assert.IsFalse(result);
        }
    }
}
