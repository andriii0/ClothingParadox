using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public class Customer : User
    {
        private List<Order> orders;
        public Customer(int id, string name, DateOnly? dateOfBirth, string phoneNumber, string email, string address,
            string password) : base(id, name, dateOfBirth, phoneNumber, email, address, password)
        {
            orders = orders ?? new List<Order>();
        }
    }
}
