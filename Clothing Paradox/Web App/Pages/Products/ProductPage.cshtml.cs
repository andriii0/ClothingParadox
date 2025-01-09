using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_App.DTO;
using Web_App.Helpers;

namespace Web_App.Pages.Products
{
    public class ProductPageModel : PageModel
    {
        public ProductManager productManager;

        public ProductModel productModel { get; set; }

        public Product product;

        [BindProperty]
        public int SelectedQuantity { get; set; }

        public ProductPageModel(ProductManager productManager)
        {
            this.productManager = productManager;
        }

        public IActionResult? OnGet(int? productId, string? errorMsg)
        {
            if (!string.IsNullOrEmpty(errorMsg))
            {
                ModelState.AddModelError(string.Empty, errorMsg);
            }
            try
            {
                product = productManager.GetProductInfo((int)productId);

                var productTagIds = product.Tags.Select(tag => tag.Id).ToList();
                HttpContext.Session.AddViewedProductTags(productTagIds);
                HttpContext.Session.AddViewedProductId(product.Id);

                productModel = new ProductModel(product);
            }
            catch (Exception e)
            {
                OnGet(productId, errorMsg: "Product was not found");
            }

            return Page();
        }

        public IActionResult OnPostAddToCart(int? productId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/Account/Login", new { errorMsg = "Please, log in before using cart." });
            }

            try
            {
                product = productManager.GetProductInfo((int)productId);

                if (SelectedQuantity <= 0 || SelectedQuantity > product.AmountInStock)
                {
                    OnGet(productId, errorMsg: "Invalid quantity. Please choose a valid amount.");
                    return Page();
                }

                productModel = new ProductModel(product);

                CartItem cartItem = new CartItem
                {
                    ProductId = product.Id,
                    Quantity = SelectedQuantity
                };

                HttpContext.Session.AddToCart(cartItem, productManager);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (NullReferenceException ex)
            {
                OnGet(productId, errorMsg: "Product was not found");
            }
            catch (Exception ex)
            {
                OnGet(productId, errorMsg: "An unexpected error occurred. Please try again later.");
            }


            return OnGet(productId, null);
        } 
    }
}
