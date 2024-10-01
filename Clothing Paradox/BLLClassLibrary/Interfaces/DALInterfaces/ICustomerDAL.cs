using BLLClassLibrary.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Interfaces.DALInterfaces
{
    public interface ICustomerDAL
    {
        public bool CreateCustomer(Customer employee);
        public Customer ReadCustomer(int id);
        public bool UpdaterCustomer(Customer employee);
        public bool DeleteCustomer(Customer employee);
    }
}
