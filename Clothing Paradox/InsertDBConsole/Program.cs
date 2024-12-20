using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml.Linq;
using GroqApiLibrary;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

class Program
{
    static async Task Main(string[] args)
    {
        const string baseUrl = "https://www.grailed.com/categories/all";
        const int productLimit = 100; 
        const int imageLimit = 2;   
        string prompt =
            $"Generate a short (2 sentences) product description for a product from the brand 'nike' called fancy gangsta shee'.";



        Console.WriteLine("Начинаем сбор данных о продуктах...");

        try
        {
            var productData = await ParseDataGrailed.FetchProductData(baseUrl, productLimit, imageLimit);

            Console.WriteLine("\nДанные о продуктах:");
            foreach (var product in productData)
            {
                Console.WriteLine($"Бренд: {product.Brand}");
                Console.WriteLine($"Название: {product.Name}");
                Console.WriteLine($"Цена: {product.Price}");
                Console.WriteLine($"Описание: {product.Description}");
                Console.WriteLine("Изображения:");
                foreach (var image in product.Images)
                {
                    Console.WriteLine(image);
                }
                Console.WriteLine(new string('-', 50));
            }
            Console.WriteLine("\nСбор данных завершён!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}