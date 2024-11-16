using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;
using BLLClassLibrary.Strategies;

namespace BLLClassLibrary.Managers
{
    public class DiscountManager
    {
        private IDiscountDAL discountDAL;
        private DiscountStrategyFactory strategyFactory;

        public DiscountManager(IDiscountDAL discountDAL)
        {
            this.discountDAL = discountDAL;
            this.strategyFactory = new DiscountStrategyFactory();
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
            var strategy = strategyFactory.GetStrategy(discount);
            return strategy.ApplyDiscount(totalAmount, discount);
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


