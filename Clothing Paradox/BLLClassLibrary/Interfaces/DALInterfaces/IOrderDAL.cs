using BLLClassLibrary.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Interfaces.DALInterfaces
{
    public interface IOrderDAL
    {
        public void AddOrder(Order order, Customer customer);
        public void UpdateOrder(Order order);
        public void DeleteOrder(Order order);
        public string GetOrderInfo(int id);
    }
}
