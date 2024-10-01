using BLLClassLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public class NewProduct: Product
    {
        public DateOnly releaseDate { get; private set; }

        NewProduct(DateOnly releaseDate, int id, string name, string brand, string madeOf, string originCountry,
            Size size,
            ProductType productType) : base(id, name, brand, madeOf, originCountry, size, productType)
        {
            this.releaseDate = releaseDate;
        }
    }
}
