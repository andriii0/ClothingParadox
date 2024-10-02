using BLLClassLibrary.Interfaces.DALInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;

namespace BLLClassLibrary.Managers
{
    public class UserManager
    {
        private IUserDAL userDAL;

        public UserManager(IUserDAL userDAL) 
        {
            this.userDAL = userDAL;
        }

        public void AddUser(User user, int password)
        {
            userDAL.AddUser(user, password);
        }
        public void UpdateUser(User user)
        {
            userDAL.UpdateUser(user);
        }
        public void DeleteUser(User user)
        {
            userDAL.DeleteUser(user);
        }
        public void GetUserInfo(int id)
        {
            userDAL.GetUserInfo(id);
        }

        public bool CheckPassword(User user, int password)
        {
            if (userDAL.CheckPassword(user, password) == false)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

    }
}
