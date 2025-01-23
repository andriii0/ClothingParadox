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
            Validate(user);
            ValidatePassword(password);
            string salt = GenerateSalt();
            user.PasswordSalt = salt;
            user.PasswordHash = HashPassword(password, salt);
            return userDAL.AddUser(user);
        }
        public bool UpdateUser(User user)
        {
            Validate(user);
            return userDAL.UpdateUser(user);
        }
        public bool UpdateUser(User user, string? currentPassword = null)
        {
            Validate(user);
            if (!string.IsNullOrEmpty(currentPassword) && !CheckPassword(user, currentPassword))
            {
                return false;
            }

            return userDAL.UpdateUser(user);
        }
        public bool UpdateUser(User user, string currentPassword, string newPassword)
        {
            Validate(user);
            if (!CheckPassword(user, currentPassword))
            {
                return false; 
            }
            ValidatePassword(newPassword);

            string salt = GenerateSalt();
            user.PasswordSalt = salt;
            user.PasswordHash = HashPassword(newPassword, salt);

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
            User user = GetUserInfo(id);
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
            User user = GetUserInfoByEmail(email);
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
            if (user != null)
            {
                string hashedPassword = HashPassword(password, user.PasswordSalt);
                return user.PasswordHash == hashedPassword;
            }

            return false;
        }
        private string HashPassword(string password, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                var combinedBytes = Encoding.UTF8.GetBytes(password + salt);
                var hash = sha256.ComputeHash(combinedBytes);
                return Convert.ToBase64String(hash);
            }
        }
        private string GenerateSalt()
        {
            byte[] saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }
        public List<User> GetAllUsers()
        {
            return userDAL.GetAllUsers();
        }
        public bool ValidateEmail(string email)
        {
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            bool succes = Regex.IsMatch(email, emailPattern);
            if (!succes)
            {
                throw new InvalidOperationException("Invalid email format!");
            }
            return true;
        }

        public bool ValidatePhone(string phone)
        {
            string phonePattern = @"^\+?[1-9]\d{1,14}$";
            bool succes = Regex.IsMatch(phone, phonePattern);
            if (!succes)
            {
                throw new InvalidOperationException("Invalid phone number format!");
            }
            return true;
        }

        public bool ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("Password cannot be empty!");
            }

            if (password.Length < 4)
            {
                throw new InvalidOperationException("Password must be at least 4 characters long!");
            }

            return true;
        }

        public bool Validate(User user)
        {
            if (user == null)
            {
                throw new InvalidOperationException("User cannot be null!");
            }

            ValidateEmail(user.Email);
            ValidatePhone(user.PhoneNumber);

            return true;
        }
        public bool CheckIfUserExists(string email)
        {
            List<User> users = GetAllUsers();
            return users.Any(user => user.Email == email);
        }
        public int GetUserCount()
        {
            return userDAL.GetUserCount();
        }
    }
}
