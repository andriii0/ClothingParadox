using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public class Customer : User
    {
        private List<Order> orders;
        public Customer(int id, string name, DateOnly dateOfBirth, string phoneNumber, string email, string address,
            int? imageId) : base(id, name, dateOfBirth, phoneNumber, email, address, imageId)
        {
            orders = orders ?? new List<Order>();
        }
    }
}
