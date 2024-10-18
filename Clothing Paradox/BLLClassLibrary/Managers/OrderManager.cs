using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;

namespace BLLClassLibrary.Managers
{
    public class OrderManager
    {
        private IOrderDAL orderDAL;
        public OrderManager(IOrderDAL orderDAL)
        {
            this.orderDAL = orderDAL;
        }

        public void AddOrder(Order order, Customer customer)
        {
            orderDAL.AddOrder(order, customer);
        }
        public void UpdateOrder(Order order)
        {
            orderDAL.UpdateOrder(order);
        }
        public void DeleteOrder(Order order)
        {
            orderDAL.DeleteOrder(order);
        }

        public string GetOrderInfo(int id)
        {
            string info = orderDAL.GetOrderInfo(id);
            return info;
        }
    }
}
