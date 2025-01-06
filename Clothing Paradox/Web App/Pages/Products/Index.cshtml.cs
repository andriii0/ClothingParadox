using Microsoft.AspNetCore.Mvc.RazorPages;
using BLLClassLibrary.Entities;
using DAL;
using System.Collections.Generic;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Web_App.ViewModels;

namespace Web_App.Pages.Products
{
    public class IndexModel : PageModel
    {
        private const int RECOMMENDED_PRODUCTS = 8;

        private ProductManager productManager;
        private TagManager tagManager;

        public List<CategoryViewModel> TopCategories { get; private set; }
        public List<Product> RecommendedProducts { get; private set; }

        public IndexModel(ProductManager productManager, TagManager tagManager)
        {
            this.productManager = productManager;
            this.tagManager = tagManager;

            TopCategories = new List<CategoryViewModel>
            {
                new CategoryViewModel { Name = "Topwear" },
                new CategoryViewModel { Name = "Bottomwear" },
                new CategoryViewModel { Name = "Footwear" },
                new CategoryViewModel { Name = "Accessories" },
                new CategoryViewModel { Name = "Outerwear" },
                new CategoryViewModel { Name = "Unisex" },
                new CategoryViewModel { Name = "Men" },
                new CategoryViewModel { Name = "Women" }
            };
        }

        public void OnGet()
        {
            List<int> viewedProductTagIds = HttpContext.Session.GetViewedProductTags();
            List<int> viewedProductIds = HttpContext.Session.GetViewedProductIds();

            if (viewedProductTagIds != null && viewedProductTagIds.Any())
            {
                var recommendedProductIds = tagManager.GetProductIdsByTags(viewedProductTagIds);

                RecommendedProducts = recommendedProductIds
                    .Where(productId => !viewedProductIds.Contains(productId))
                    .OrderBy(_ => Guid.NewGuid()) 
                    .Take(RECOMMENDED_PRODUCTS)
                    .Select(productId => productManager.GetProductInfo(productId))
                    .Where(product => product != null)
                    .ToList();
            }
            else
            {
                RecommendedProducts = productManager
                    .SearchProductsPaged("", null, null, true, null, null, 0, RECOMMENDED_PRODUCTS); 
            }
        }




        public JsonResult OnGetLazyLoadProducts(string? search, int skip, int take)
        {
            var products = productManager.SearchProductsPaged(search, null, skip, take)
                .Select(product => new
                {
                    product.Id,
                    product.Name,
                    product.Price,
                    DiscountPrice = product.DiscountStrategy != null
                        ? product.GetPriceWithDiscount()
                        : (decimal?)null,
                    ImageUrl = product.Images?.FirstOrDefault()
                });

            return new JsonResult(new { products });
        }
    }
}