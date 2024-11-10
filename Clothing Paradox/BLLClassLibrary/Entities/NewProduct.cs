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

        public NewProduct(DateOnly releaseDate, int id, string name, string brand, string madeOf, string originCountry,
            Size size,
            int amountinStock, List<Tag> tags, string? imageId) : base(id, name, brand, madeOf, originCountry, size, amountinStock, tags, imageId)
        {
            this.releaseDate = releaseDate;
        }
    }
}
