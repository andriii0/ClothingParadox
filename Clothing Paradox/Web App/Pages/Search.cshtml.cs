using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_App.DTO;

namespace Web_App.Pages.Products
{
    public class SearchPageModel : PageModel
    {
        private ProductManager productManager;
        public const int ITEMS_PER_PAGE = 12; //4 products per 3 lines

        [BindProperty]
        public SearchModel SearchModel { get; set; }

        public int Page { get; private set; }
        public int TotalProducts { get; private set; }
        public List<Product> Products { get; private set; }

        public SearchPageModel(ProductManager productManager)
        {
            this.productManager = productManager;
            this.SearchModel = new SearchModel();
            this.Products = new List<Product>();
        }

        public int CountProducts()
        {
            return productManager.CountProductsBySearch(SearchModel.Search, null);
        }

        public IActionResult? OnGet(int? searchPage, string? search)
        {
            Page = searchPage ?? 1;
            if (Page < 1) Page = 1;

            SearchModel.Search = search?.Trim() ?? string.Empty;

            TotalProducts = CountProducts();

            Products = productManager.SearchProducts(SearchModel.Search, null)
                .Skip((Page - 1) * ITEMS_PER_PAGE)
                .Take(ITEMS_PER_PAGE)
                .ToList();

            return null;
        }
    }
}
