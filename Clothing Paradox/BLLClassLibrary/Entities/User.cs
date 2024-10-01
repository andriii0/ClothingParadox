using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public abstract class User
    {
        public int id { get; set; }
        public string name { get; private set; }
        public DateOnly dateOfBirth { get; private set; }   //DateOnly
        public string phoneNumber { get; private set; }
        public string email { get; private set; }
        public string? address { get; private set; }
        public int? imageId { get; private set; }

        public User(int id, string name, DateOnly dateOfBirth, string phoneNumber, string email, string? address, int? imageId)
        {
            this.id = id;
            this.name = name;
            this.dateOfBirth = dateOfBirth;
            this.phoneNumber = phoneNumber;
            this.email = email;
            this.address = address;
            this.imageId = imageId;
        }
    }
}
