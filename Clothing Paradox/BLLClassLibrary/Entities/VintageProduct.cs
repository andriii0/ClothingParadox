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
        public Condition Condition { get; private set; }

        public VintageProduct(Condition condition, int id, string name, string brand, string description, string madeOf,
            string originCountry, Size size, int amountInStock, decimal price, List<Tag> tags,
            List<string>? images, int salesCount, DateOnly? releaseDate, Discount? discount)
            : base(id, name, brand, description, madeOf, originCountry, size, amountInStock, price, tags, images, salesCount, releaseDate, discount)
        {
            this.Condition = condition;
        }
        public override decimal GetRecommendedPrice()
        {
            if (!ReleaseDate.HasValue)
                return Price;

            int yearsOld = DateOnly.FromDateTime(DateTime.Now).Year - ReleaseDate.Value.Year;

            decimal multiplier = Condition switch
            {
                Condition.Perfect => 1 + (0.05m * yearsOld), 
                Condition.Good => 1 + (0.03m * yearsOld),    
                Condition.Bad => 1.0m,                     
                _ => 1.0m                                   
            };

            return Price * multiplier;
        }
    }
}
