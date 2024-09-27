using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public abstract class User
    {
        private int id;
        private string name;
        private DateOnly dateOfBirth;
        private string phoneNumber;
        private string email;
        private string address;

        public User(int id, string name, DateOnly dateOfBirth, string phoneNumber, string email, string address)
        {
            this.id = id;
            this.name = name;
            this.dateOfBirth = dateOfBirth;
            this.phoneNumber = phoneNumber;
            this.email = email;
            this.address = address;
        }
    }
}
