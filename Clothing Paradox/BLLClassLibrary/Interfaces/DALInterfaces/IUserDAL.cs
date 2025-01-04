using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Interfaces.DALInterfaces
{
    public interface IUserDAL
    {
        bool AddUser(User user);
        bool UpdateUser(User user);
        bool DeleteUser(User user);
        User GetUserInfo(int id);
        User GetUserInfoByEmail(string email);
        List<User> GetAllUsers();
        int GetUserCount();

    }

}
