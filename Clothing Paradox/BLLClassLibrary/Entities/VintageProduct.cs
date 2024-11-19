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
            List<string>? images, DateOnly? releaseDate)
            : base(id, name, brand, description, madeOf, originCountry, size, amountInStock, price, tags, images, releaseDate)
        {
            this.Condition = condition;
        }
        public override void GetPrice()
        {
            if (!ReleaseDate.HasValue) return;

            int yearsOld = DateOnly.FromDateTime(DateTime.Now).Year - ReleaseDate.Value.Year;

            switch (Condition)
            {
                case Condition.Perfect:
                    // If condition is perfect - price increases by 5%
                    Price *= 1 + (0.05m * yearsOld);
                    break;

                case Condition.Good:
                    // If condition is good - price increases by 3%
                    Price *= 1 + (0.03m * yearsOld);
                    break;

                case Condition.Bad:
                    // price is the same if condition is bad
                    break;
            }
        }
    }
}
