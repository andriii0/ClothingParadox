using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Interfaces.DALInterfaces;
using BLLClassLibrary.Managers;
using DALClassLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using DAL;
using BLLClassLibrary.Strategies;

namespace InsertDBConsole
{
    public class GetEntityData
    {
        private static readonly Random RandomGenerator = new Random();
        private static readonly ITagDAL TagDal = new TagDB();
        private static readonly IProductImageDAL imageDal = new ProductImageDB();
        private static readonly TagManager TagManager = new TagManager(TagDal);
        private static readonly DiscountStrategyPicker discountStrategyFactory = new DiscountStrategyPicker();
        private static readonly IDiscountDAL discountDal = new DiscountDB();
        private static readonly DiscountManager discountManager = new DiscountManager(discountDal, discountStrategyFactory);
        private static readonly IProductDAL productDal = new ProductDB(TagDal, imageDal, discountDal);
        private static readonly ProductManager productManager = new ProductManager(productDal, imageDal, discountManager);

        public static List<Product> CreateProductsFromParsedData(List<ParsedProduct> parsedProducts)
        {
            var products = new List<Product>();

            foreach (var parsedProduct in parsedProducts)
            {
                var existingProduct = productManager.ProductExists(parsedProduct.Name, parsedProduct.Brand);

                if (existingProduct)
                {
                    Console.WriteLine($"Продукт '{parsedProduct.Name}' уже существует в базе данных.");
                    continue;
                }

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

                Product product;

                if (RandomGenerator.Next(0, 2) == 0)
                {
                    product = new DefaultProduct(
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
                        releaseDate,
                        null
                    );
                }
                else
                {
                    Condition condition = (Condition)RandomGenerator.Next(0, Enum.GetValues(typeof(Condition)).Length);

                    product = new VintageProduct(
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
                        releaseDate,
                        null
                    );
                }

                productManager.AddProduct(product);
                Console.WriteLine($"Продукт '{parsedProduct.Name}' был добавлен в базу данных.");

                products.Add(product);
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

        private static DateOnly GetRandomReleaseDate()
        {
            return DateOnly.FromDateTime(DateTime.Now.AddDays(-RandomGenerator.Next(1, 10000)));
        }


        private static List<Tag> GetRandomTags()
        {
            var allTags = TagManager.GetAllTags();
            var tags = new List<Tag>();

            if (allTags == null || !allTags.Any())
            {
                Console.WriteLine("No tags available in TagManager.");
                return tags;
            }

            int numberOfTags = RandomGenerator.Next(1, Math.Min(5, allTags.Count));

            var randomIndexes = new HashSet<int>();
            while (randomIndexes.Count < numberOfTags)
            {
                randomIndexes.Add(RandomGenerator.Next(0, allTags.Count));
            }

            foreach (var index in randomIndexes)
            {
                tags.Add(allTags[index]);
            }

            return tags;
        }
    }
}
