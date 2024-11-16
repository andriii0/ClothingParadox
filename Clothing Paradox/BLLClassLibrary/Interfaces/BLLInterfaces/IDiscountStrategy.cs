using BLLClassLibrary.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Interfaces.BLLInterfaces
{
    public interface IDiscountStrategy
    {
        decimal ApplyDiscount(decimal totalAmount, Discount discount);
    }
}
