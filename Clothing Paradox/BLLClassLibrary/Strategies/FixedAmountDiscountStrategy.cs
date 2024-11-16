using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.BLLInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Strategies
{
    public class FixedAmountDiscountStrategy : IDiscountStrategy
    {
        public decimal ApplyDiscount(decimal totalAmount, Discount discount)
        {
            return totalAmount - discount.Value;
        }
    }

}
