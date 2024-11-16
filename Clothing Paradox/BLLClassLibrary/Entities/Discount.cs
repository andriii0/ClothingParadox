using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public class Discount
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public decimal Value { get; set; } 
        public bool IsPercentage { get; set; }
        public int ProductId { get; set; }

        public Discount(int id, string name, decimal value, bool isPercentage, int productId)
        {
            Id = id;
            Name = name;
            Value = value;
            IsPercentage = isPercentage;
            ProductId = productId;
        }
    }
}

