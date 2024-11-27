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
            discount.Id = discounts.Count + 1;
            discounts.Add(discount);
            return true;
        }

        public bool DeleteDiscount(int id)
        {
            var discount = discounts.Find(d => d.Id == id);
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
            return discounts.Find(d => d.Id == id);
        }

        public Discount? GetDiscountByProductId(int productId)
        {
            return discounts.Find(d => d.ProductId == productId);
        }

        public bool UpdateDiscount(Discount discount)
        {
            var existing = discounts.Find(d => d.Id == discount.Id);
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
