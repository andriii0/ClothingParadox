using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_App.DTO;
using Web_App.Helpers;

namespace Web_App.Pages
{
    public class CartModel : PageModel
    {
        public List<CartItem> CartItems { get; private set; } = new List<CartItem>();
        public decimal TotalPrice => CartItems.Sum(x => x.Price * x.Quantity);

        public void OnGet()
        {
            CartItems = HttpContext.Session.GetCart();
        }

        public IActionResult OnPostRemove(int productId)
        {
            HttpContext.Session.RemoveFromCart(productId);

            return RedirectToPage();
        }

        public IActionResult OnPostClear()
        {
            HttpContext.Session.ClearCart();
            return RedirectToPage();
        }
    }
}
