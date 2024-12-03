using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_App.DTO;

namespace Web_App.Pages.Products
{
    public class SearchPageModel : PageModel
    {
        private readonly ProductManager _productManager;
        public const int ITEMS_PER_PAGE = 10;

        [BindProperty]
        public SearchModel SearchModel { get; set; } = new SearchModel();

        public int Page { get; private set; }
        public List<Product> Products { get; private set; } = new List<Product>();

        public SearchPageModel(ProductManager productManager)
        {
            _productManager = productManager;
        }

        public int CountProducts()
        {
            return _productManager.GetAllProducts()
                .Count(p => string.IsNullOrEmpty(SearchModel.Search) ||
                            p.Name.Contains(SearchModel.Search, StringComparison.OrdinalIgnoreCase) ||
                            p.Brand.Contains(SearchModel.Search, StringComparison.OrdinalIgnoreCase));
            //  TODO in DB layer
        }

        public IActionResult OnGet(string? search, int? searchPage)
        {
            Page = searchPage ?? 1;
            if (Page < 1) Page = 1;

            SearchModel.Search = search?.Trim() ?? string.Empty;

            var allProducts = _productManager.GetAllProducts()
                .Where(p => string.IsNullOrEmpty(SearchModel.Search) ||
                            p.Name.Contains(SearchModel.Search, StringComparison.OrdinalIgnoreCase) ||
                            p.Brand.Contains(SearchModel.Search, StringComparison.OrdinalIgnoreCase))
                .ToList(); //  TODO in DB layer

            Products = allProducts
                .Skip((Page - 1) * ITEMS_PER_PAGE)
                .Take(ITEMS_PER_PAGE)
                .ToList();

            return null;
        }
    }
}
