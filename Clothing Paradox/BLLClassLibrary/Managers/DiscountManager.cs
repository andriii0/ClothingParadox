using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.BLLInterfaces;
using BLLClassLibrary.Interfaces.DALInterfaces;
using BLLClassLibrary.Strategies;

namespace BLLClassLibrary.Managers
{
    public class DiscountManager
    {
        private IDiscountDAL discountDAL;
        private DiscountStrategyFactory discountStrategyFactory;

        public DiscountManager(IDiscountDAL discountDAL, DiscountStrategyFactory discountStrategyFactory)
        {
            this.discountDAL = discountDAL;
            this.discountStrategyFactory = discountStrategyFactory; 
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

        public void ApplyDiscount(Product product)
        {
            Discount? discount = GetDiscountByProductId(product.Id);
            IDiscountStrategy? strategy = discountStrategyFactory.GetStrategy(discount);
            product.discount = discount;
            product.DiscountStrategy = strategy;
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


