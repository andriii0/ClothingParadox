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
            if (users.Any(u => u.Email == user.Email)) return false;
            user.Id = users.Count + 1; 
            users.Add(user);
            return true;
        }

        public bool UpdateUser(User user)
        {
            var existingUser = users.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser == null) return false;

            users.Remove(existingUser);
            users.Add(user);
            return true;
        }

        public bool DeleteUser(User user)
        {
            return users.Remove(user);
        }

        public User GetUserInfo(int id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }

        public User GetUserInfoByEmail(string email)
        {
            return users.FirstOrDefault(u => u.Email == email);
        }

        public List<User> GetAllUsers()
        {
            return new List<User>(users);
        }
    }
}
