using BLLClassLibrary.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Interfaces.DALInterfaces
{
    public interface IUserDAL
    {
        public int? AddUser(User user, int password);
        public int? UpdateUser(User user);
        public int? DeleteUser(User user);
        public User GetUserInfo(int id);
        public User GetUserInfoByEmail(string email);
        public bool CheckPassword(User user, string password);
        public List<User> GetAllUsers();
    }
}
