using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.BLLInterfaces;
using BLLClassLibrary.Interfaces.DALInterfaces;

namespace BLLClassLibrary.Managers
{
    public class OrderManager
    {
        private IOrderDAL orderDAL;
        private DiscountManager discountManager;

        public OrderManager(IOrderDAL orderDAL, DiscountManager discountManager)
        {
            this.orderDAL = orderDAL;
            this.discountManager = discountManager;
        }

        public bool AddOrder(Order order, User user, int? discountId = null)
        {
            if (user != null)
            {
                if (order.Products.Count > 0 && order.TotalAmount > 0)
                {
                    if (discountId.HasValue)
                    {
                        Discount? discount = discountManager.GetDiscountById(discountId.Value);
                        if (discount != null)
                        {
                            foreach (var product in order.Products.Keys)
                            {
                                discountManager.ApplyDiscount(product);
                            }
                        }
                    }
                    else
                    {
                        foreach (var product in order.Products.Keys)
                        {
                            discountManager.ApplyDiscount(product);
                        }
                    }

                    order.TotalAmount = order.Products.Sum(p => p.Key.GetPriceWithDiscount() * p.Value);

                    return orderDAL.AddOrder(order, user);
                }
            }
            return false;
        }

        public bool UpdateOrder(Order order)
        {
            return orderDAL.UpdateOrder(order);
        }

        public bool DeleteOrder(Order order)
        {
            return orderDAL.DeleteOrder(order);
        }

        public Order GetOrderInfo(int id)
        {
            return orderDAL.GetOrderInfo(id);
        }

        public List<Order> GetAllOrders()
        {
            return orderDAL.GetAllOrders();
        }

        public List<Order> GetUserOrders(int userId)
        {
            return orderDAL.GetUserOrders(userId);
        }

        public int GetOrderCount()
        {
            return orderDAL.GetOrderCount();
        }
    }
}