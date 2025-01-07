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
        private DiscountStrategyPicker discountStrategyFactory;

        private const int LOW_STOCK = 10;
        private const int LOW_STOCK_DISCOUNT = 10; //%
        private const int LOW_POPULARITY_THRESHOLD = 5;
        private const int LOW_POPULARITY_DISCOUNT = 15; //%

        public DiscountManager(IDiscountDAL discountDAL, DiscountStrategyPicker discountStrategyFactory)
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
                CreateHolidayDiscount(product);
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
            if (product.SalesCount < 5 && GetDiscountByProductId(product.Id) == null)
            {
                decimal fixedDiscount = CalculateFixedDiscount(product.Price);

                Discount lowPopularityDiscount = new Discount(
                    0,
                    "Low Popularity Discount",
                    fixedDiscount,
                    false, // Fixed discount
                    product.Id
                );

                CreateDiscount(lowPopularityDiscount);
            }
        }

        private decimal CalculateFixedDiscount(decimal price)
        {
            if (price > 150)
            {
                return 25;
            }
            else if (price > 100)
            {
                return 15;
            }
            else if (price > 80)
            {
                return 10;
            }
            else if (price > 20)
            {
                return 5;
            }
            else if (price > 10)
            {
                return 2;
            }

            return 0;
        }

        public void CreateHolidayDiscount(Product product)
        {
            var holidayDiscounts = new Dictionary<string, (DateOnly Start, DateOnly End, decimal DiscountPercentage)>
            {
                {
                    "New Year Discount",
                    (new DateOnly(DateTime.Now.Year, 12, 25), new DateOnly(DateTime.Now.Year + 1, 1, 5), 20m)
                },
                {
                    "Valentine's Day Discount",
                    (new DateOnly(DateTime.Now.Year, 2, 10), new DateOnly(DateTime.Now.Year, 2, 15), 15m)
                },
                {
                    "Black Friday Discount",
                    (new DateOnly(DateTime.Now.Year, 11, 24), new DateOnly(DateTime.Now.Year, 11, 27), 25m)
                }
            };

            var today = DateOnly.FromDateTime(DateTime.Now);

            foreach (var holiday in holidayDiscounts)
            {
                if (today >= holiday.Value.Start && today <= holiday.Value.End)
                {
                    if (GetDiscountByProductId(product.Id) == null)
                    {
                        Discount holidayDiscount = new Discount(
                            0,
                            holiday.Key,
                            holiday.Value.DiscountPercentage,
                            true,
                            product.Id
                        );

                        CreateDiscount(holidayDiscount);
                    }
                }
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
                else if (discount.Name == "Low Popularity Discount" && product.SalesCount >= 5)
                {
                    DeleteDiscount(discount.Id);
                }
                else
                {
                    var holidayDiscounts = new Dictionary<string, (DateOnly Start, DateOnly End)>
                    {
                        {
                            "New Year Discount",
                            (new DateOnly(DateTime.Now.Year, 12, 25), new DateOnly(DateTime.Now.Year + 1, 1, 5))
                        },
                        {
                            "Valentine's Day Discount",
                            (new DateOnly(DateTime.Now.Year, 2, 10), new DateOnly(DateTime.Now.Year, 2, 15))
                        },
                        {
                            "Black Friday Discount",
                            (new DateOnly(DateTime.Now.Year, 11, 24), new DateOnly(DateTime.Now.Year, 11, 27))
                        }
                    };

                    if (holidayDiscounts.ContainsKey(discount.Name))
                    {
                        var holidayPeriod = holidayDiscounts[discount.Name];
                        var today = DateOnly.FromDateTime(DateTime.Now);

                        if (today > holidayPeriod.End)
                        {
                            DeleteDiscount(discount.Id);
                        }
                    }
                }
            }
        }
    }
}


