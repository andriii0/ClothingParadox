using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;

namespace BLLClassLibrary.Managers
{
    public class DiscountManager
    {
        private IDiscountDAL discountDAL;

        public DiscountManager(IDiscountDAL discountDAL)
        {
            this.discountDAL = discountDAL;
        }

        public bool CreateDiscount(Discount discount)
        {
            return discountDAL.CreateDiscount(discount);
        }

        public bool UpdateDiscount(Discount discount)
        {
            return discountDAL.UpdateDiscount(discount);
        }

        public bool DeleteDiscount(int id)
        {
            return discountDAL.DeleteDiscount(id);
        }

        public decimal ApplyDiscount(Discount discount, decimal totalAmount)
        {
            return discount.IsPercentage
                ? totalAmount - (totalAmount * discount.Value / 100)
                : totalAmount - discount.Value;
        }

        public Discount? GetDiscountById(int id)
        {
            return discountDAL.GetDiscountById(id);
        }

        public List<Discount> GetAllDiscounts()
        {
            return discountDAL.GetAllDiscounts();
        }
        public Discount? GetDiscountByProductId(int productId)
        {
            return discountDAL.GetDiscountByProductId(productId);
        }

    }
}


