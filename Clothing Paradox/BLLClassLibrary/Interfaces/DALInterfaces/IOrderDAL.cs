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
        bool AddOrder(Order order, User user);
        bool UpdateOrder(Order order);
        bool DeleteOrder(Order order);
        Order GetOrderInfo(int id);
        List<Order> GetAllOrders();
        List<Order> GetUserOrders(int userId);
        int GetOrderCount();

    }
}
