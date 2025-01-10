using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject.DAL
{
    public class FakeUserDB : IUserDAL
    {
        private List<User> users = new();

        public bool AddUser(User user)
        {
            if (users.Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
                return false;

            user.Id = users.Count + 1;
            users.Add(user);
            return true;
        }

        public bool UpdateUser(User user)
        {
            var existingUser = users.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser == null)
                return false;

            existingUser.Name = user.Name;
            existingUser.DateOfBirth = user.DateOfBirth;
            existingUser.PhoneNumber = user.PhoneNumber;
            existingUser.Email = user.Email;
            existingUser.Address = user.Address;
            existingUser.City = user.City;
            existingUser.Country = user.Country;
            existingUser.PostalCode = user.PostalCode;
            existingUser.PasswordHash = user.PasswordHash;
            existingUser.PasswordSalt = user.PasswordSalt;
            existingUser.Role = user.Role;
            existingUser.orders = new List<Order>(user.orders);
            return true;
        }

        public bool DeleteUser(User user)
        {
            var existingUser = users.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser == null)
                return false;

            return users.Remove(existingUser);
        }

        public User GetUserInfo(int id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }

        public User GetUserInfoByEmail(string email)
        {
            return users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public List<User> GetAllUsers()
        {
            return new List<User>(users);
        }

        public int GetUserCount()
        {
            return users.Count;
        }
    }
}
