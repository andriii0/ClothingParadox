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
        void AddOrder(Order order, User user);
        void UpdateOrder(Order order);
        void DeleteOrder(Order order);
        string GetOrderInfo(int id);
        List<Order> GetUserOrders(int userId);
    }
}
