using BLLClassLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public class NewProduct : Product
    {
        public DateOnly ReleaseDate { get; private set; }

        public NewProduct(DateOnly releaseDate, int id, string name, string brand, string description, string madeOf, string originCountry,
            Size size, int amountInStock, List<Tag> tags, List<string>? images)
            : base(id, name, brand, description, madeOf, originCountry, size, amountInStock, tags, images)
        {
            this.ReleaseDate = releaseDate;
        }
    }
}
