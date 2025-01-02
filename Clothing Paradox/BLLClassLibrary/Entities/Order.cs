using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Enums;

namespace BLLClassLibrary.Entities
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; private set; }
        public DateTime? Date { get; private set; }
        public OrderStatus? OrderStatus { get; private set; }
        public decimal TotalAmount { get; set; }
        public Dictionary<Product, int> Products { get; private set; } // Product with purchased amount
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }

        public Order(int orderId, int customerId, DateTime? creationDate, OrderStatus? orderStatus, Dictionary<Product, int> products, decimal totalAmount, string address, string city, string country, string postalCode)
        {
            this.OrderId = orderId;
            this.CustomerId = customerId;
            this.Date = creationDate == DateTime.MinValue ? DateTime.Now : creationDate;
            this.OrderStatus = orderStatus ?? Enums.OrderStatus.New; 
            this.Products = products;
            this.TotalAmount = totalAmount;
            this.Address = address;
            this.City = city;
            this.Country = country;
            this.PostalCode = postalCode;
        }
    }
}
