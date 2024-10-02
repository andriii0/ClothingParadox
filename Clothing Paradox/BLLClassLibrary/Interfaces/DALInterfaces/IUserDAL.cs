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
        public bool AddUser(User user, int password);
        public bool UpdateUser(User user);
        public bool DeleteUser(User user);
        public bool GetUserInfo(int id);
        public bool CheckPassword(User user, int password);
    }
}
