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
        public List<Product> Products { get; private set; } = new();
        public List<Tag> Tags { get; private set; } = new();
        public List<Condition> Conditions { get; private set; } = Enum.GetValues<Condition>().ToList();

        public int PageSize { get; set; } = 21;
        public int CurrentPage { get; private set; }
        public int TotalProductsCount { get; private set; }

        public int TotalPages { get; private set; }
        public int StartPage { get; private set; }
        public int EndPage { get; private set; }

        public SearchPageModel(ProductManager productManager, TagManager tagManager)
        {
            this.productManager = productManager;
            this.tagManager = tagManager;
            SearchModel = new SearchModel();
        }

        public IActionResult OnGet(int? currentPage, SearchModel searchModel)
        {
            if (searchModel != null)
            {
                SearchModel = searchModel;
                SearchModel.IncludeVintage = true;
            }

            Search(currentPage ?? 1);

            return Page();
        }


        public void OnPost(int currentPage = 1)
        {
            Search(currentPage);
            if (SearchModel.IncludeVintage == null)
            {
                SearchModel.IncludeVintage = true;
            }
        }

        private void Search(int currentPage)
        {
            Tags = tagManager.GetAllTags();


            TotalProductsCount = productManager.CountProductsBySearch(
                SearchModel.Name,
                SearchModel.Brand,
                SearchModel.CollectionName,
                SearchModel.IncludeVintage,
                SearchModel.Condition,
                Tags.Where(t => SearchModel.Tags.Contains(t.Name)).ToList()
            );

            TotalPages = TotalProductsCount > 0
                ? (int)Math.Ceiling((double)TotalProductsCount / PageSize)
                : 1;

            CurrentPage = Math.Clamp(currentPage, 1, TotalPages);

            StartPage = Math.Max(1, CurrentPage - 10);
            EndPage = Math.Min(TotalPages, CurrentPage + 10);

            int skip = (CurrentPage - 1) * PageSize;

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

            if (Products.Count == 0 && CurrentPage > 1)
            {
                Search(CurrentPage - 1);
            }
        }
        public string GeneratePageUrl(int page)
        {
            var queryParams = new Dictionary<string, string?>
            {
                { "currentPage", page.ToString() },
                { "name", SearchModel.Name },
                { "brand", SearchModel.Brand },
                { "collectionName", SearchModel.CollectionName },
                { "includeVintage", SearchModel.IncludeVintage.ToString() },
                { "condition", SearchModel.Condition?.ToString() },
                { "tags", SearchModel.Tags != null && SearchModel.Tags.Any() ? string.Join(",", SearchModel.Tags) : null }
            };

            var queryString = string.Join("&", queryParams
                .Where(kvp => !string.IsNullOrEmpty(kvp.Value))
                .Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value!)}"));

            return $"/Search?{queryString}";
        }

    }
}