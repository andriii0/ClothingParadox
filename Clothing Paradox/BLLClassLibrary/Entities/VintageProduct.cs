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
        public Condition condition { get; set; }

        public VintageProduct(Condition condition, int id, string name, string brand, string madeOf, string originCountry, Size size,
            int amountinStock, List<Tag> tags, string? imageId) : base(id, name, brand, madeOf, originCountry, size, amountinStock, tags, imageId)
        {
            this.condition = condition;
        }
    }
}
