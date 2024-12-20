using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml.Linq;
using BLLClassLibrary.Managers;
using GroqApiLibrary;
using InsertDBConsole;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

class Program
{
    static async Task Main(string[] args)
    {
        const string baseUrl = "https://www.grailed.com/categories/all";
        const int productLimit = 2;
        const int imageLimit = 2;

        Console.WriteLine("Начинаем сбор данных о продуктах...");

        try
        {
            // Получение данных о продуктах
            var productData = await ParseDataGrailed.FetchProductData(baseUrl, productLimit, imageLimit);

            Console.WriteLine("\nОбработка данных и создание объектов продуктов...");

            // Преобразование данных в объекты Product и добавление в базу данных
            var createdProducts = GetEntityData.CreateProductsFromParsedData(productData);

            Console.WriteLine("\nСозданные продукты:");
            foreach (var product in createdProducts)
            {
                Console.WriteLine($"Продукт добавлен: {product.Name} ({product.Brand}) - ${product.Price}");
            }

            Console.WriteLine("\nРабота завершена!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

}