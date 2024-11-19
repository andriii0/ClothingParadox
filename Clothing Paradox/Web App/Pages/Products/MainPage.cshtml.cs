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
        public readonly int ITEMS_PER_PAGE = 10;

        private readonly ProductManager productManager;

        public int Page { get; private set; }
        public Product[] Products { get; private set; }

        public string? Search { get; set; }

        public IndexModel(ProductManager productManager)
        {
            this.productManager = productManager;
            Products = Array.Empty<Product>();
            Search = string.Empty;
        }

        public int CountProducts()
        {
            return productManager.GetAllProducts()
                .Count(p => string.IsNullOrEmpty(Search) || p.Name.Contains(Search, StringComparison.OrdinalIgnoreCase));
        }

        public IActionResult OnGet(string? search, int? searchPage)
        {
            Page = searchPage ?? 1;
            if (Page < 1) Page = 1;

            Search = search?.Trim() ?? string.Empty;

            List<Product> allProducts = productManager.GetAllProducts()
                .Where(p => string.IsNullOrEmpty(Search) || p.Name.Contains(Search, StringComparison.OrdinalIgnoreCase) || p.Brand.Contains(Search, StringComparison.OrdinalIgnoreCase))
                .ToList();

            Products = allProducts
                .Skip((Page - 1) * ITEMS_PER_PAGE)
                .Take(ITEMS_PER_PAGE)
                .ToArray();

            return null;
        }


        public IActionResult OnPost()
        {
            Products = Array.ConvertAll(productManager.GetAllProducts().Count(p => string.IsNullOrEmpty(Search) || p.Name.Contains(Search, StringComparison.OrdinalIgnoreCase)));
            string trimmedSearch = Search?.Trim() ?? string.Empty;
            return RedirectToPage("/Products/MainPage", new { searchPage = 1, search = trimmedSearch });
        }

    }
}