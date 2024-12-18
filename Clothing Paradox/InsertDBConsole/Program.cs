using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using System.Xml;

namespace ProductGeneratorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string url = "https://www.grailed.com/shop"; // URL для парсинга
            string imageFolderPath = @"C:\Images"; // Путь к папке с картинками
            int productCount = 1000;

            Console.WriteLine("Парсим данные...");
            List<string> productNames = ParseProductNames(url);

            Console.WriteLine($"Найдено {productNames.Count} имен продуктов.");
            if (!Directory.Exists(imageFolderPath))
            {
                Console.WriteLine("Папка с изображениями не найдена.");
                return;
            }

            Console.WriteLine("Загружаем изображения...");
            List<string> imagePaths = LoadImages(imageFolderPath);
            if (imagePaths.Count == 0)
            {
                Console.WriteLine("Картинки не найдены.");
                return;
            }

            Console.WriteLine($"Найдено {imagePaths.Count} изображений.");

            Console.WriteLine("Создаем продукты...");
            List<Product> products = GenerateProducts(productNames, imagePaths, productCount);

            Console.WriteLine($"Сгенерировано {products.Count} продуктов.");

            // Пример вывода первых 10 продуктов
            foreach (var product in products.Take(10))
            {
                Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Price: {product.Price:C}, Images: {string.Join(", ", product.Images)}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static List<string> ParseProductNames(string url)
        {
            List<string> productNames = new List<string>();

            HtmlWeb web = new HtmlWeb();
            HtmlDocument doc = web.Load(url);

            // Пример: парсинг названий продуктов
            var nodes = doc.DocumentNode.SelectNodes("//h3[contains(@class, 'product-card-title')]"); // Заменить селектор под конкретный сайт
            if (nodes != null)
            {
                productNames = nodes.Select(node => node.InnerText.Trim()).ToList();
            }

            return productNames;
        }

        static List<string> LoadImages(string folderPath)
        {
            return Directory.GetFiles(folderPath, "*.*")
                            .Where(file => file.EndsWith(".jpg") || file.EndsWith(".png") || file.EndsWith(".jpeg"))
                            .ToList();
        }

        static List<Product> GenerateProducts(List<string> productNames, List<string> imagePaths, int count)
        {
            Random random = new Random();
            List<Product> products = new List<Product>();

            for (int i = 0; i < count; i++)
            {
                int id = i + 1;
                string name = productNames[random.Next(productNames.Count)];
                string brand = $"Brand {random.Next(1, 10)}";
                string description = $"Description for {name}";
                string madeOf = "Material " + (char)random.Next('A', 'Z');
                string originCountry = "Country " + (char)random.Next('A', 'Z');
                Size size = (Size)random.Next(0, Enum.GetValues(typeof(Size)).Length);
                int amountInStock = random.Next(1, 100);
                decimal price = Math.Round((decimal)random.NextDouble() * 100, 2);
                List<Tag> tags = new List<Tag> { new Tag($"Tag{random.Next(1, 5)}") };
                List<string> images = imagePaths.OrderBy(_ => random.Next()).Take(random.Next(1, 4)).ToList();
                int salesCount = random.Next(0, 1000);
                DateOnly? releaseDate = random.Next(0, 2) == 1 ? DateOnly.FromDateTime(DateTime.Now.AddDays(-random.Next(0, 1000))) : null;

                // Генерация типа продукта
                Product product;
                if (random.Next(0, 2) == 0) // 50% шанс на DefaultProduct
                {
                    product = new DefaultProduct(
                        collectionName: $"Collection {random.Next(1, 5)}",
                        id: id,
                        name: name,
                        brand: brand,
                        description: description,
                        madeOf: madeOf,
                        originCountry: originCountry,
                        size: size,
                        amountInStock: amountInStock,
                        price: price,
                        tags: tags,
                        images: images,
                        salesCount: salesCount,
                        releaseDate: releaseDate
                    );
                }
                else // 50% шанс на VintageProduct
                {
                    product = new VintageProduct(
                        condition: (Condition)random.Next(0, Enum.GetValues(typeof(Condition)).Length),
                        id: id,
                        name: name,
                        brand: brand,
                        description: description,
                        madeOf: madeOf,
                        originCountry: originCountry,
                        size: size,
                        amountInStock: amountInStock,
                        price: price,
                        tags: tags,
                        images: images,
                        salesCount: salesCount,
                        releaseDate: releaseDate
                    );
                }

                products.Add(product);
            }

            return products;
        }
    }
}
