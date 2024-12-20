using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using GroqApiLibrary;
using InsertDBConsole;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI; 

class ParseDataGrailed
{
    private static int n = 1;

    public static async Task<List<ParsedProduct>> FetchProductData(string baseUrl, int productLimit, int imageLimit)
    {
        var products = new List<ParsedProduct>();

        try
        {
            var productLinks = GetProductLinksWithSelenium(baseUrl, productLimit);
            Console.WriteLine("Ссылки найдены:");
            foreach (var link in productLinks)
            {
                Console.WriteLine(link);
            }
            foreach (var productLink in productLinks)
            {
                var (images, brand, name, price) = GetProductDetailsWithSelenium(productLink, imageLimit);

                if (!string.IsNullOrEmpty(brand) && !string.IsNullOrEmpty(name) && images.Count > 0)
                {
                    string description = await GenerateDescription(brand, name, price); 

                    products.Add(new ParsedProduct
                    {
                        Name = name,
                        Brand = brand,
                        Description = description, 
                        Price = price,
                        Images = images
                    });
                }
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        return products;
    }

    private static List<string> GetProductLinksWithSelenium(string url, int limit)
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--disable-blink-features=AutomationControlled");
        options.AddArgument(
            "user-agent=Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/113.0.0.0 Safari/537.36");
        var productLinks = new HashSet<string>(); // Используем HashSet, чтобы исключить дубликаты

        try
        {
            using (var driverService = ChromeDriverService.CreateDefaultService())
            {
                driverService.SuppressInitialDiagnosticInformation = true;
                driverService.HideCommandPromptWindow = true;

                using (var driver = new ChromeDriver(driverService, options))
                {
                    driver.Navigate().GoToUrl(url);

                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
                    wait.Until(d => d.FindElements(By.CssSelector("#CategoryPage > div.FiltersInstantSearch > div.feed-and-filters > div.right > div a")).Count > 0);

                    int previousCount = 0;
                    int retries = 0;

                    while (productLinks.Count < limit && retries < 10) 
                    {
                        var linkElements = driver.FindElements(By.CssSelector("#CategoryPage > div.FiltersInstantSearch > div.feed-and-filters > div.right > div a"));
                        foreach (var element in linkElements)
                        {
                            var href = element.GetAttribute("href");
                            if (!string.IsNullOrEmpty(href) && !href.EndsWith("/similar")) 
                            {
                                productLinks.Add(href);
                                if (productLinks.Count == limit)
                                    break;
                            }
                        }

                        if (productLinks.Count == previousCount)
                        {
                            retries++;
                            ((IJavaScriptExecutor)driver).ExecuteScript("window.scrollBy(0, document.body.scrollHeight);");
                            Thread.Sleep(2000); 
                        }
                        else
                        {
                            retries = 0; 
                        }

                        previousCount = productLinks.Count;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Selenium error: {ex.Message}");
        }

        return productLinks.ToList(); 
    }


    private static (List<string>, string, string, string) GetProductDetailsWithSelenium(string url, int limit)
    {
        var imageUrls = new List<string>();
        string productBrand = string.Empty;
        string productName = string.Empty;
        string productPrice = string.Empty;

        try
        {
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddArgument(
                "user-agent=Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/113.0.0.0 Safari/537.36");

            using (var driverService = ChromeDriverService.CreateDefaultService())
            {
                driverService.SuppressInitialDiagnosticInformation = true;
                driverService.HideCommandPromptWindow = true;

                using (var driver = new ChromeDriver(driverService, options))
                {
                    driver.Navigate().GoToUrl(url);

                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
                    wait.Until(d => d.FindElements(By.CssSelector("img[class*='Photo_picture__']")).Count > 0);

                    try
                    {
                        var brandElement = driver.FindElement(By.CssSelector("a[class*='Designers_designer__']"));
                        productBrand = brandElement.Text;
                    }
                    catch (NoSuchElementException)
                    {
                        Console.WriteLine("Не удалось найти бренд продукта.");
                    }

                    try
                    {
                        var nameElement = driver.FindElement(By.CssSelector("h1[class*='Details_title__']"));
                        productName = nameElement.Text;
                    }
                    catch (NoSuchElementException)
                    {
                        Console.WriteLine("Не удалось найти название продукта.");
                    }

                    try
                    {
                        var priceElement = driver.FindElement(By.CssSelector("span[class*='Money_root__']"));
                        productPrice = priceElement.Text;
                    }
                    catch (NoSuchElementException)
                    {
                        Console.WriteLine("Не удалось найти цену продукта.");
                    }

                    var imageElements = driver.FindElements(By.CssSelector("img[class*='Photo_picture__']"));
                    foreach (var element in imageElements)
                    {
                        var src = element.GetAttribute("src");
                        if (!string.IsNullOrEmpty(src))
                        {
                            imageUrls.Add(src);
                        }
                        else
                        {
                            var srcset = element.GetAttribute("srcset");
                            if (!string.IsNullOrEmpty(srcset))
                            {
                                var srcsetUrls = srcset.Split(',');
                                var largestImage = srcsetUrls[^1].Split(' ')[0];
                                imageUrls.Add(largestImage);
                            }
                        }

                        if (imageUrls.Count == limit)
                            break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Selenium error: {ex.Message}");
        }

        return (imageUrls, productBrand, productName, productPrice);
    }

    private static async Task<string> GenerateDescription(string brand, string name, string price)
    {
       string prompt = $"Generate a 2-sentence product description for a product named {name} from the brand {brand} that costs {price}, directly describing its features and appeal without any introductory phrases.";

        var apiKey =
            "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";
        try
        {
            var groqApi = new GroqApiClient(apiKey);
            var request = new JsonObject
            {
                ["model"] = "llama3-8b-8192",
                ["messages"] = new JsonArray
                {
                    new JsonObject
                    {
                        ["role"] = "user",
                        ["content"] = prompt
                    }
                }
            };
            var result = await groqApi.CreateChatCompletionAsync(request);
            Console.WriteLine(n);
            n++;
            return (result?["choices"]?[0]?["message"]?["content"]?.ToString());
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return "Error generating description.";
        }
    }

}
