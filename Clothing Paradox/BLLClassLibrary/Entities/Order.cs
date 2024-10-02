using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Enums;

namespace BLLClassLibrary.Entities
{
    public class Order
    {
        public int orderId { get; private set; }
        public DateTime date { get; private set; }
        public OrderStatus orderStatus { get; private set; }
        public List<Product> Products { get; private set; }

        public Order(int orderId, DateTime creationDate, OrderStatus orderStatus, List<Product> products)
        {
            this.orderId = orderId;
            this.date = creationDate;
            this.orderStatus = orderStatus;
            Products = products ?? new List<Product>();

        }
    }
}
