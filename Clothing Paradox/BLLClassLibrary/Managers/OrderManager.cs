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

        public void AddOrder(Order order, User user, int? discountId = null)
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

            orderDAL.AddOrder(order, user);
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
            return orderDAL.GetOrderInfo(id);
        }


        public List<Order> GetUserOrders(int userId)
        {
            return orderDAL.GetUserOrders(userId);
        }
    }
}