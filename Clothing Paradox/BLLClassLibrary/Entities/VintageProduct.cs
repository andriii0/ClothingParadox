using BLLClassLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public class VintageProduct : Product
    {
        private Condition condition;

        public VintageProduct(Condition condition, int id, string name, string brand, string madeOf, string originCountry, Size size,
            ProductType productType) : base(id, name, brand, madeOf, originCountry, size, productType)
        {
            this.condition = condition;
        }
    }
}
