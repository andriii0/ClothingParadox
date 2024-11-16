using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.BLLInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Strategies
{
    public class PercentageDiscountStrategy : IDiscountStrategy
    {
        public decimal ApplyDiscount(decimal totalAmount, Discount discount)
        {
            return totalAmount - (totalAmount * discount.Value / 100);
        }
    }

}
