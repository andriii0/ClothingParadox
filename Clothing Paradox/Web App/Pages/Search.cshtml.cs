using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_App.DTO;

namespace Web_App.Pages.Products
{
    public class SearchPageModel : PageModel
    {
        private readonly ProductManager productManager;
        public const int ITEMS_PER_PAGE = 10;

        [BindProperty]
        public SearchModel SearchModel { get; set; } = new SearchModel();

        public int Page { get; private set; }
        public List<Product> Products { get; private set; } = new List<Product>();

        public SearchPageModel(ProductManager productManager)
        {
            this.productManager = productManager;
        }

        public int CountProducts()
        {
            return productManager.SearchProducts(SearchModel.Search).Count;
        }

        public IActionResult OnGet(string? search, int? searchPage)
        {
            Page = searchPage ?? 1;
            if (Page < 1) Page = 1;

            SearchModel.Search = search?.Trim() ?? string.Empty;

            var allProducts = productManager.SearchProducts(SearchModel.Search);

            Products = allProducts
                .Skip((Page - 1) * ITEMS_PER_PAGE)
                .Take(ITEMS_PER_PAGE)
                .ToList();

            return null;
        }
    }
}
