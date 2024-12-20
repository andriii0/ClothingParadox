using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsertDBConsole
{
    public class GetEntityData
    {
        private static readonly Random RandomGenerator = new Random();

        public static List<Product> CreateProductsFromParsedData(List<ParsedProduct> parsedProducts)
        {
            var products = new List<Product>();

            foreach (var parsedProduct in parsedProducts)
            {
                // Генерация случайных данных для недостающих свойств
                int id = RandomGenerator.Next(1000, 9999);
                string madeOf = GetRandomMaterial();
                string originCountry = GetRandomCountry();
                Size size = (Size)RandomGenerator.Next(1, Enum.GetValues(typeof(Size)).Length);
                int amountInStock = RandomGenerator.Next(1, 100);
                decimal price = decimal.Parse(parsedProduct.Price.Trim('$'));
                int salesCount = RandomGenerator.Next(0, 1000);
                DateOnly? releaseDate = GetRandomReleaseDate();
                var tags = GetRandomTags();
                string? collectionName = RandomGenerator.Next(0, 2) == 0 ? "Exclusive Collection" : null;

                // Создание продукта (DefaultProduct или VintageProduct)
                if (RandomGenerator.Next(0, 2) == 0)
                {
                    var defaultProduct = new DefaultProduct(
                        collectionName,
                        id,
                        parsedProduct.Name,
                        parsedProduct.Brand,
                        parsedProduct.Description,
                        madeOf,
                        originCountry,
                        size,
                        amountInStock,
                        price,
                        tags,
                        parsedProduct.Images,
                        salesCount,
                        releaseDate
                    );
                    products.Add(defaultProduct);
                }
                else
                {
                    Condition condition = (Condition)RandomGenerator.Next(0, Enum.GetValues(typeof(Condition)).Length);

                    var vintageProduct = new VintageProduct(
                        condition,
                        id,
                        parsedProduct.Name,
                        parsedProduct.Brand,
                        parsedProduct.Description,
                        madeOf,
                        originCountry,
                        size,
                        amountInStock,
                        price,
                        tags,
                        parsedProduct.Images,
                        salesCount,
                        releaseDate
                    );
                    products.Add(vintageProduct);
                }
            }

            return products;
        }

        private static string GetRandomMaterial()
        {
            var materials = new[] { "Cotton", "Leather", "Polyester", "Silk", "Wool" };
            return materials[RandomGenerator.Next(materials.Length)];
        }

        private static string GetRandomCountry()
        {
            var countries = new[] { "USA", "Italy", "Japan", "France", "Germany" };
            return countries[RandomGenerator.Next(countries.Length)];
        }

        private static DateOnly? GetRandomReleaseDate()
        {
            return RandomGenerator.Next(0, 2) == 0
                ? DateOnly.FromDateTime(DateTime.Now.AddDays(-RandomGenerator.Next(1, 1000)))
                : null;
        }

        private static List<Tag> GetRandomTags()
        {
            var tags = new List<Tag>();
            int numberOfTags = RandomGenerator.Next(1, 5);

            for (int i = 0; i < numberOfTags; i++)
            {
                tags.Add(new Tag { Name = $"Tag{RandomGenerator.Next(1, 100)}" });
            }

            return tags;
        }
    }
}
