using BLLClassLibrary.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Interfaces.DALInterfaces
{
    public interface IDiscountDAL
    {
        public bool CreateDiscount(Discount discount);
        public bool UpdateDiscount(Discount discount);
        public bool DeleteDiscount(int id);
        public List<Discount> GetAllDiscounts();
        public Discount? GetDiscountById(int id);
        public Discount? GetDiscountByProductId(int productId);
    }
}
