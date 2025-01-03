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

        private const int LOW_STOCK = 10;
        private const int LOW_STOCK_DISCOUNT = 10; //%
        private const int LOW_POPULARITY_THRESHOLD = 5;
        private const int LOW_POPULARITY_DISCOUNT = 15; //%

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
            if (product != null)
            {
                Discount? discount = GetDiscountByProductId(product.Id);
                CreateLowStockDiscount(product); // low stock discount
                CreateLowPopularityDiscount(product);
                RemoveInvalidDiscounts(product);

                IDiscountStrategy? strategy = discountStrategyFactory.GetStrategy(discount);
                product.discount = discount;
                product.DiscountStrategy = strategy;
            }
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

        public void CreateLowStockDiscount(Product product)
        {
            if (product.AmountInStock < LOW_STOCK && GetDiscountByProductId(product.Id) == null)
            {
                Discount lowStockDiscount = new Discount(
                    0,
                    "Low Stock Discount",
                    LOW_STOCK_DISCOUNT,
                    true,
                    product.Id
                );

                CreateDiscount(lowStockDiscount);
            }
        }

        public void CreateLowPopularityDiscount(Product product)
        {
            if (product.SalesCount < LOW_POPULARITY_THRESHOLD && GetDiscountByProductId(product.Id) == null)
            {
                Discount lowPopularityDiscount = new Discount(
                    0,
                    "Low Popularity Discount",
                    LOW_POPULARITY_DISCOUNT,
                    true,
                    product.Id
                );

                CreateDiscount(lowPopularityDiscount);
            }
        }

        public void RemoveInvalidDiscounts(Product product)
        {
            Discount? discount = GetDiscountByProductId(product.Id);

            if (discount != null)
            {
                if (discount.Name == "Low Stock Discount" && product.AmountInStock >= LOW_STOCK)
                {
                    DeleteDiscount(discount.Id);
                }

                if (discount.Name == "Low Popularity Discount" && product.SalesCount >= LOW_POPULARITY_THRESHOLD)
                {
                    DeleteDiscount(discount.Id);
                }
            }

        }
    }
}


