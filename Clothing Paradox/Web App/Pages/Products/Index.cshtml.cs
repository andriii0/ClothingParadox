using Microsoft.AspNetCore.Mvc.RazorPages;
using BLLClassLibrary.Entities;
using DAL;
using System.Collections.Generic;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;

namespace Web_App.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly ProductManager productManager;

        public int ITEMS_PER_PAGE { get; } = 20;
        private const int LATEST_PRODUCTS = 10;
        public int Page { get; private set; }
        public List<Product> Products { get; private set; } = new List<Product>();
        public List<Product> LatestProducts { get; private set; } = new List<Product>();
        public Product? MostExpensiveProduct { get; private set; }

        public IndexModel(ProductManager productManager)
        {
            this.productManager = productManager;
        }

        public void OnGet(int? page)
        {
            Page = page ?? 1;

            var allProducts = productManager.GetAllProducts().ToList();

            Products = allProducts
                .Skip((Page - 1) * ITEMS_PER_PAGE)
                .Take(ITEMS_PER_PAGE)
                .ToList();

            LatestProducts = allProducts
                .OrderByDescending(p => p.Id)
                .Take(LATEST_PRODUCTS)
                .ToList();

            MostExpensiveProduct = allProducts
                .OrderByDescending(p => p.Price)
                .FirstOrDefault();
        }
    }
}