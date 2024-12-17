using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_App.DTO;
using Web_App.Helpers;

namespace Web_App.Pages
{
    public class CartModel : PageModel
    {
        private readonly ProductManager productManager;

        public CartModel(ProductManager productManager)
        {
            this.productManager = productManager;
        }
        public List<(CartItem CartItem, Product Product)> CartItems { get; set; }
        public decimal TotalPrice => CartItems.Sum(item => item.Product.GetPriceWithDiscount() * item.CartItem.Quantity);

        public void OnGet()
        {
            var cart = HttpContext.Session.GetCart();
            CartItems = cart.Select(item =>
            {
                var product = productManager.GetProductInfo(item.ProductId);
                return (item, product);
            }).ToList();
        }

        public IActionResult OnPostRemove(int productId)
        {
            HttpContext.Session.RemoveFromCart(productId, productManager);

            return RedirectToPage();
        }

        public IActionResult OnPostClear() //
        {
            HttpContext.Session.ClearCart(productManager);
            return RedirectToPage();
        }

        public IActionResult OnPostClearCart() // automated clearing cart when closing browser
        {
            HttpContext.Session.ClearCart(productManager);
            return new EmptyResult(); 
        }
    }
}
