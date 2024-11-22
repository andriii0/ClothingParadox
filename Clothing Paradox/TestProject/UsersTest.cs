using Microsoft.VisualStudio.TestTools.UnitTesting;
using BLLClassLibrary.Managers;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Moq;
using BLLClassLibrary.Enums;

namespace TestProject
{
    [TestClass]
    public class UserManagerTests
    {
        private Mock<IUserDAL> _mockUserDAL;
        private UserManager _userManager;

        [TestInitialize]
        public void Setup()
        {
            _mockUserDAL = new Mock<IUserDAL>();
            _userManager = new UserManager(_mockUserDAL.Object);
        }

        [TestMethod]
        public void AddUser_ValidUser_ReturnsTrue()
        {
            // Arrange
            var user = new User(
                id: 1,
                name: "Test User",
                dateOfBirth: new DateOnly(1990, 1, 1),
                phoneNumber: "1234567890",
                email: "testexamplecom",
                address: "Test Address",
                passwordHash: "", 
                orders: new List<Order>(),
                role: Role.Customer
            );
            string password = "securepassword";

            _mockUserDAL.Setup(ud => ud.AddUser(It.IsAny<User>())).Returns(true);

            var result = _userManager.AddUser(user, password);

            Assert.IsTrue(result);
            Assert.IsNotNull(user.PasswordHash); 
            _mockUserDAL.Verify(ud => ud.AddUser(user), Times.Once);
        }

        [TestMethod]
        public void ValidateEmail_ValidEmail_ReturnsTrue()
        {
            string email = "valid.email@example.com";

            var result = _userManager.ValidateEmail(email);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidateEmail_InvalidEmail_ReturnsFalse()
        {
            string email = "invalid-email";

            var result = _userManager.ValidateEmail(email);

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
            _mockUserDAL.Setup(ud => ud.GetUserInfo(1)).Returns(user);

            var result = _userManager.GetUserInfo(1);

            Assert.IsNotNull(result);
            Assert.AreEqual(user.Email, result.Email);
            _mockUserDAL.Verify(ud => ud.GetUserInfo(1), Times.Once);
        }

        [TestMethod]
        public void CheckPassword_ValidPassword_ReturnsTrue()
        {
            // Arrange
            var user = new User(
                id: 1,
                name: "Test User",
                dateOfBirth: new DateOnly(1990, 1, 1),
                phoneNumber: "1234567890",
                email: "test@example.com",
                address: "Test Address",
                passwordHash: Convert.ToBase64String(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes("securepassword"))),
                orders: new List<Order>(),
                role: Role.Customer
            );
            _mockUserDAL.Setup(ud => ud.GetUserInfoByEmail("test@example.com")).Returns(user);

            var result = _userManager.CheckPassword("test@example.com", "securepassword");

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
                passwordHash: Convert.ToBase64String(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes("securepassword"))),
                orders: new List<Order>(),
                role: Role.Customer
            );
            _mockUserDAL.Setup(ud => ud.GetUserInfoByEmail("test@example.com")).Returns(user);

            var result = _userManager.CheckPassword("test@example.com", "wrongpassword");

            Assert.IsFalse(result);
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
            _mockUserDAL.Setup(ud => ud.GetAllUsers()).Returns(users);

            var result = _userManager.GetAllUsers();

            Assert.AreEqual(2, result.Count);
            _mockUserDAL.Verify(ud => ud.GetAllUsers(), Times.Once);
        }
    }
}
