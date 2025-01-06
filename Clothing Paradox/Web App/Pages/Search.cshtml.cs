using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_App.DTO;

namespace Web_App.Pages
{
    public class SearchPageModel : PageModel
    {
        private ProductManager productManager;
        private TagManager tagManager;

        [BindProperty]
        public SearchModel SearchModel { get; set; }
        public int TotalProductsCount { get; set; }
        public List<Product> Products { get; private set; }
        public List<Tag> Tags { get; private set; }
        public List<Condition> Conditions { get; private set; }

        public int PageSize { get; set; } = 21;
        public int currentPage { get; set; }

        public SearchPageModel(ProductManager productManager, TagManager tagManager)
        {
            this.productManager = productManager;
            this.tagManager = tagManager;
            this.SearchModel = new SearchModel();
            this.Products = new List<Product>();
            this.Tags = new List<Tag>();
            this.Conditions = Enum.GetValues<Condition>().ToList();
        }

        public IActionResult? OnGet(
            int? currentPage,
            string? name,
            string? brand,
            string? collectionName,
            bool? includeVintage,
            Condition? condition,
            string[]? tags)
        {
            if (includeVintage == false || includeVintage == null)
            {
                condition = null;
            }

            SearchModel.Name = name;
            SearchModel.Brand = brand;
            SearchModel.CollectionName = collectionName;
            SearchModel.IncludeVintage = includeVintage ?? true;
            SearchModel.Condition = condition;
            SearchModel.Tags = tags?.ToList() ?? new List<string>();

            Tags = tagManager.GetAllTags();

            TotalProductsCount = productManager.CountProductsBySearch(
                SearchModel.Name,
                SearchModel.Brand,
                SearchModel.CollectionName,
                SearchModel.IncludeVintage,
                SearchModel.Condition,
                Tags.Where(t => SearchModel.Tags.Contains(t.Name)).ToList()
            );

            int totalPages = TotalProductsCount > 0
                ? (int)Math.Ceiling((double)TotalProductsCount / PageSize)
                : 1;

            this.currentPage = Math.Clamp(currentPage ?? 1, 1, totalPages);

            int skip = (this.currentPage - 1) * PageSize;

            Products = productManager.SearchProductsPaged(
                SearchModel.Name,
                SearchModel.Brand,
                SearchModel.CollectionName,
                SearchModel.IncludeVintage,
                SearchModel.Condition,
                Tags.Where(t => SearchModel.Tags.Contains(t.Name)).ToList(),
                skip,
                PageSize
            );

            return Page();
        }

        public string GeneratePageUrl(int page)
        {
            var queryParams = new Dictionary<string, string?>
            {
                { "currentPage", page.ToString() },
                { "name", SearchModel.Name },
                { "brand", SearchModel.Brand },
                { "collectionName", SearchModel.CollectionName },
                { "includeVintage", SearchModel.IncludeVintage?.ToString() },
                { "condition", SearchModel.Condition?.ToString() },
                { "tags", SearchModel.Tags != null && SearchModel.Tags.Count > 0 ? string.Join(",", SearchModel.Tags) : null }
            };

            var queryString = string.Join("&", queryParams
                .Where(kvp => !string.IsNullOrEmpty(kvp.Value))
                .Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value!)}"));

            return $"/Search?{queryString}";
        }

    }
}