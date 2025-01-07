using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_App.DTO;
using Web_App.Helpers;

namespace Web_App.Pages
{
    [Authorize]
    public class CartModel : PageModel
    {
        private ProductManager productManager;

        public CartModel(ProductManager productManager)
        {
            this.productManager = productManager;
        }

        public List<(CartItem CartItem, Product Product)> CartItems { get; set; }

        public decimal TotalPrice =>
            CartItems.Sum(item => item.Product.GetPriceWithDiscount() * item.CartItem.Quantity);

        public void OnGet(string? errorMsg)
        {
            if (!string.IsNullOrEmpty(errorMsg))
            {
                ModelState.AddModelError(string.Empty, errorMsg);
            }

            var cart = HttpContext.Session.GetCart();
            CartItems = cart.Select(item =>
            {
                var product = productManager.GetProductInfo(item.ProductId);
                return (item, product);
            }).ToList();
        }

        public IActionResult OnPostDecreaseQuantity(int productId)
        {
            try
            {
                CartService.DecreaseQuantity(HttpContext.Session, productId, productManager);
                return RedirectToPage();
            }
            catch (InvalidOperationException ex)
            {
                OnGet(errorMsg: ex.Message);
                return Page();
            }
        }

        public IActionResult OnPostIncreaseQuantity(int productId)
        {
            try
            {
                CartService.IncreaseQuantity(HttpContext.Session, productId, productManager);
                return RedirectToPage();
            }
            catch (InvalidOperationException ex)
            {
                OnGet(errorMsg: ex.Message);
                return Page();
            }
        }



    public IActionResult OnPostRemoveItem(int productId)
        {
            HttpContext.Session.RemoveFromCart(productId, productManager);

            return RedirectToPage();
        }

        public IActionResult OnPostClear()
        {
            HttpContext.Session.ClearCart(productManager);
            return RedirectToPage();
        }
    }
}
