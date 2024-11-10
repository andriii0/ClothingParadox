using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Enums;

namespace BLLClassLibrary.Entities
{
    public abstract class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Brand { get; private set; }
        public string MadeOf { get; private set; }
        public string OriginCountry { get; private set; }
        public Size Size {get; private set; }
        public int AmountInStock { get; private set; }
        public List<Tag>? Tags { get; private set; }
        public string? imageId { get; private set; }  

        public Product(int id, string name, string brand, string madeOf, string originCountry, Size size,
            int amountInStock, List<Tag>? tags, string? imageId)
        {
            this.Id = id;
            this.Name = name;
            this.Brand = brand;
            this.MadeOf = madeOf;
            this.OriginCountry = originCountry;
            this.Size = size;
            this.AmountInStock = amountInStock;
            this.Tags = tags ?? new List<Tag>();
            this.imageId = imageId;
        }

    }
}
