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
        int? AddUser(User user);
        int? UpdateUser(User user);
        int? DeleteUser(User user);
        User GetUserInfo(int id);
        User GetUserInfoByEmail(string email);
        List<User> GetAllUsers();
    }
}
