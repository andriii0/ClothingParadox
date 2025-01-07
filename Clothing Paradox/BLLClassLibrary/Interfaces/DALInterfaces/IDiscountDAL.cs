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
        bool CreateDiscount(Discount discount);
        bool UpdateDiscount(Discount discount);
        bool DeleteDiscount(int id);
        List<Discount> GetAllDiscounts();
        Discount? GetDiscountById(int id);
        Discount? GetDiscountByProductId(int productId);
        List<Discount> GetDiscountsByProductId(int productId);
    }
}
