using BLLClassLibrary.Enums;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public class DefaultProduct : Product
    {
        public string? CollectionName { get; set; }

        public DefaultProduct(string? collectionName, int id, string name, string brand, string description, string madeOf,
            string originCountry, Size size, int amountInStock, decimal price, List<Tag> tags,
            List<string>? images, int salesCount, DateOnly? releaseDate, Discount? discount)
            : base(id, name, brand, description, madeOf, originCountry, size, amountInStock, price, tags, images, salesCount, releaseDate, discount)
        {
            this.CollectionName = collectionName;
        }
        public override decimal GetRecommendedPrice()
        {
            if (ReleaseDate.HasValue)
            {
                double daysDifference = (DateTime.Now - ReleaseDate.Value.ToDateTime(TimeOnly.MinValue)).TotalDays;

                if (daysDifference <= 30)
                {
                    return Price * 1.10m;
                }
            }

            return Price;
        }
    }
}
