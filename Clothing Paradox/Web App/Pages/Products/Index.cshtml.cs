using Microsoft.AspNetCore.Mvc.RazorPages;
using BLLClassLibrary.Entities;
using DAL;
using System.Collections.Generic;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Web_App.ViewModels;

namespace Web_App.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly ProductManager productManager;

        public List<CategoryViewModel> TopCategories { get; private set; }

        public IndexModel(ProductManager productManager)
        {
            this.productManager = productManager;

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