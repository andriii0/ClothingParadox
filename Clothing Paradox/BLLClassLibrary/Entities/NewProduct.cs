using BLLClassLibrary.Enums;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public class NewProduct : Product
    {
        public string? collectionName { get; private set; }

        public NewProduct(string? collectionName, int id, string name, string brand, string description, string madeOf,
            string originCountry, Size size, int amountInStock, decimal price, List<Tag> tags,
            List<string>? images, DateOnly? releaseDate)
            : base(id, name, brand, description, madeOf, originCountry, size, amountInStock, price, tags, images, releaseDate)
        {
            this.collectionName = collectionName;
        }
    }
}
