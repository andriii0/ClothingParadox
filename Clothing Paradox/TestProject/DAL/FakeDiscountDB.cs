using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject.DAL
{
    public class FakeDiscountDB : IDiscountDAL
    {
        private List<Discount> discounts = new List<Discount>();

        public bool CreateDiscount(Discount discount)
        {
            if (discounts.Any(d => d.ProductId == discount.ProductId))
            {
                return false;
            }

            discount.Id = discounts.Any() ? discounts.Max(d => d.Id) + 1 : 1;
            discounts.Add(discount);
            return true;
        }


        public bool DeleteDiscount(int id)
        {
            Discount discount = discounts.FirstOrDefault(d => d.Id == id);
            if (discount != null)
            {
                discounts.Remove(discount);
                return true;
            }
            return false;
        }

        public List<Discount> GetAllDiscounts()
        {
            return new List<Discount>(discounts);
        }

        public Discount? GetDiscountById(int id)
        {
            return discounts.FirstOrDefault(d => d.Id == id);
        }

        public Discount? GetDiscountByProductId(int productId)
        {
            return discounts.FirstOrDefault(d => d.ProductId == productId);
        }

        public List<Discount> GetDiscountsByProductId(int productId)
        {
            return discounts.Where(d => d.ProductId == productId).ToList();
        }

        public bool UpdateDiscount(Discount discount)
        {
            Discount? existing = discounts.FirstOrDefault(d => d.Id == discount.Id);
            if (existing != null)
            {
                existing.Name = discount.Name;
                existing.Value = discount.Value;
                existing.IsPercentage = discount.IsPercentage;
                existing.ProductId = discount.ProductId;
                return true;
            }
            return false;
        }
    }
}
