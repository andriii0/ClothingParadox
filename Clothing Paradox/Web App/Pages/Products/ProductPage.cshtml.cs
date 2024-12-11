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

        [BindProperty]
        public int SelectedQuantity { get; set; }

        public ProductPageModel(ProductManager productManager)
        {
            this.productManager = productManager;
        }
        public IActionResult? OnGet(int? productId)
        {
            if (productId == null)
            {
                ModelState.AddModelError("", "Product was not found.");
                return RedirectToPage("/Products/Index");
            }
            Product product = productManager.GetProductInfo((int)productId);
            if (product == null)
            {
                ModelState.AddModelError("", "Product was not found.");
                return RedirectToPage("/Products/Index");
            }

            productModel = new ProductModel(product);

            return Page();
        }

        public IActionResult OnPostAddToCart(int? productId)
        {
            try
            {
                if (productId == null)
                {
                    ModelState.AddModelError("", "Product not found.");
                    return Page();
                }

                Product product = productManager.GetProductInfo((int)productId);
                if (product == null)
                {
                    ModelState.AddModelError("", "Product is not available.");
                    return Page();
                }

                productModel = new ProductModel(product);

                CartItem cartItem = new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.GetPriceWithDiscount(),
                    Quantity = SelectedQuantity
                };

                HttpContext.Session.AddToCart(cartItem, this.productManager);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An unexpected error occurred. Please try again later.");
            }

            return OnGet(productId); //when returning just page it does not update amount in stock ; when returning RedirectToPage it does not shows model Errors
        } // so i came up with onGet
    }
}
