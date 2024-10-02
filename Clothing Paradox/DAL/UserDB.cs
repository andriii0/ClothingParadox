using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;
using DALClassLibrary;

namespace DAL
{
    public class UserDB: MainDB, IUserDAL
    {

        public bool AddUser(User user, int password)
        {
            throw new NotImplementedException();
        }

        public bool UpdateUser(User user)
        {
            throw new NotImplementedException();
        }

        public bool DeleteUser(User user)
        {
            throw new NotImplementedException();
        }

        public bool GetUserInfo(int id)
        {
            throw new NotImplementedException();
        }
        public bool CheckPassword(User user, int password)
        {
            throw new NotImplementedException();
        }
    }
}
