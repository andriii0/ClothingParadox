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
        public User GetUserInfo(int id)
        {
            return userDAL.GetUserInfo(id);
        }
        public User GetUserInfoByEmail(string email)
        {
            return userDAL.GetUserInfoByEmail(email);
        }

        public bool CheckPassword(string email, string password)
        {
            User user = GetUserInfoByEmail(email);
            if (user == null || user.Email != email)
            {
                return false;
            }


            // to be hashed later on
            if (user.Password == password)
            {
                return true; 
            }
            else
            {
                return false; 
            }
        }

        public List<User> GetAllUsers()
        {
            return userDAL.GetAllUsers();
        }

    }
}
