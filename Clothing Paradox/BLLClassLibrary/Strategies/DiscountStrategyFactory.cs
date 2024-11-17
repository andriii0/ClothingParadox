using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.BLLInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Strategies
{
    public class DiscountStrategyFactory
    {
        public IDiscountStrategy? GetStrategy(Discount discount)
        {
            if (discount == null)
            {
                return null;
            }
            if (discount.IsPercentage)
            {
                return new PercentageDiscountStrategy();
            }
            else
            {
                return new FixedAmountDiscountStrategy();
            }
        }
    }


}
