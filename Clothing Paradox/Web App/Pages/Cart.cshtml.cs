using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_App.DTO;
using Web_App.Helpers;

namespace Web_App.Pages
{
    public class CartModel : PageModel
    {
        private readonly ProductManager _productManager;

        public CartModel(ProductManager productManager)
        {
            _productManager = productManager;
        }

        public List<CartItem> CartItems { get; private set; } = new List<CartItem>();
        public decimal TotalPrice => CartItems.Sum(x => x.Price * x.Quantity);

        public void OnGet()
        {
            CartItems = HttpContext.Session.GetCart();
        }

        public IActionResult OnPostRemove(int productId)
        {
            HttpContext.Session.RemoveFromCart(productId, _productManager);

            return RedirectToPage();
        }

        public IActionResult OnPostClear() //
        {
            HttpContext.Session.ClearCart(_productManager);
            return RedirectToPage();
        }

        public IActionResult OnPostClearCart() // automated clearing cart when closing browser
        {
            HttpContext.Session.ClearCart(_productManager);
            return new EmptyResult(); 
        }
    }
}
