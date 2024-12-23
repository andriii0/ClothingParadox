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
            user.PasswordHash = HashPassword(password);
            return userDAL.AddUser(user);
        }
        public bool UpdateUser(User user)
        {
            return userDAL.UpdateUser(user);
        }
        public bool UpdateUser(User user, string currentPassword, string newPassword)
        {
            if (!CheckPassword(user, currentPassword))
            {
                return false; 
            }

            user.PasswordHash = HashPassword(newPassword);

            return UpdateUser(user);
        }
        public bool DeleteUser(User user)
        {
            return userDAL.DeleteUser(user);
        }
        public User GetUserInfo(int id)
        {
            return userDAL.GetUserInfo(id);
        }
        public User GetUserInfo(int id, string password)
        {
            User user = userDAL.GetUserInfo(id);
            bool passResult = CheckPassword(user, password);
            if (user != null && passResult)
            {
                return user;
            }
            else
            {
                return null;
            }
        }
        public User GetUserInfoByEmail(string email)
        {
            return userDAL.GetUserInfoByEmail(email);
        }
        public User GetUserInfoByEmail(string email, string password)
        {
            User user = userDAL.GetUserInfoByEmail(email);
            bool passResult = CheckPassword(user, password);
            if (user != null && passResult)
            {
                return user;
            }
            else
            {
                return null;
            }
        }
        private bool CheckPassword(User user, string password)
        {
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
        public bool CheckIfUserExists(string email)
        {
            List<User> users = GetAllUsers();
            return users.Any(user => user.Email == email);
        }

    }
}
