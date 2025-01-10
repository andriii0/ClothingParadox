using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject.DAL
{
    public class FakeOrderDB : IOrderDAL
    {
        private List<Order> orders;
        private IProductDAL productDal;
        private int nextOrderId;

        public FakeOrderDB(IProductDAL productDal)
        {
            this.productDal = productDal;
            orders = new List<Order>();
            nextOrderId = 1;
        }

        public bool AddOrder(Order order, User user)
        {
            order.OrderId = nextOrderId++;
            order.CustomerId = user.Id;
            orders.Add(order);

            Dictionary<Product, int> products = GetOrderProducts(order.OrderId);
            foreach (var productEntry in products)
            {
                Product product = productDal.GetProductInfo(productEntry.Key.Id);
                if (product != null)
                {
                    product.AmountInStock -= productEntry.Value;
                    product.SalesCount += productEntry.Value;
                    productDal.UpdateProduct(product);
                }
            }

            return true;
        }

        public bool UpdateOrder(Order order)
        {
            Order existingOrder = GetOrderInfo(order.OrderId);
            if (existingOrder == null) return false;

            existingOrder.Date = order.Date;
            existingOrder.TotalAmount = order.TotalAmount;
            existingOrder.OrderStatus = order.OrderStatus;
            existingOrder.Address = order.Address;
            existingOrder.City = order.City;
            existingOrder.Country = order.Country;
            existingOrder.PostalCode = order.PostalCode;

            Dictionary<Product, int> updatedProducts = GetOrderProducts(order.OrderId);
            existingOrder.Products = updatedProducts;

            return true;
        }

        public bool DeleteOrder(Order order)
        {
            return orders.Remove(order);
        }

        public Order GetOrderInfo(int id)
        {
            return orders.Find(o => o.OrderId == id);
        }

        public List<Order> GetAllOrders()
        {
            return new List<Order>(orders);
        }

        public List<Order> GetUserOrders(int userId)
        {
            return orders.FindAll(o => o.CustomerId == userId);
        }

        public int GetOrderCount()
        {
            return orders.Count;
        }

        private Dictionary<Product, int> GetOrderProducts(int orderId)
        {
            Order order = GetOrderInfo(orderId);
            return order != null ? order.Products : new Dictionary<Product, int>();
        }
    }
}
