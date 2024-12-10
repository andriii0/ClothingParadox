using BLLClassLibrary.Interfaces.DALInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;
using System.Text.RegularExpressions;

namespace BLLClassLibrary.Managers
{
    public class UserManager
    {
        private IUserDAL userDAL;

        public UserManager(IUserDAL userDAL)
        {
            this.userDAL = userDAL;
        }

        public bool AddUser(User user, string? password)
        {
            if (CheckIfUserExists(user.Email))
            {
                return false;
            }

            user.PasswordHash = HashPassword(password);
            return userDAL.AddUser(user);
        }

        public void UpdateUser(User user)
        {
            userDAL.UpdateUser(user);
        }

        public void DeleteUser(User user)
        {
            userDAL.DeleteUser(user);
        }

        public User GetUserInfo(int id)
        {
            return userDAL.GetUserInfo(id);
        }

        public User GetUserInfoByEmail(string email)
        {
            return userDAL.GetUserInfoByEmail(email);
        }

        public bool CheckPassword(string email, string password)
        {
            User user = GetUserInfoByEmail(email);
            if (user == null)
            {
                return false;
            }

            string hashedPassword = HashPassword(password);
            return user.PasswordHash == hashedPassword;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public List<User> GetAllUsers()
        {
            return userDAL.GetAllUsers();
        }

        public bool ValidateEmail(string email)
        {
            var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, emailPattern);
        }

        private bool CheckIfUserExists(string email)
        {
            return userDAL.GetUserInfoByEmail(email) != null;
        }
    }
}
