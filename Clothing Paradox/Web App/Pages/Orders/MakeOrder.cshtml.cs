using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Web_App.DTO;
using Web_App.Helpers;

namespace Web_App.Pages.Orders
{
    [Authorize]
    public class MakeOrderModel : PageModel
    {
        private UserManager userManager;
        private ProductManager productManager;
        private OrderManager orderManager;

        public MakeOrderModel(UserManager userManager, ProductManager productManager, OrderManager orderManager)
        {
            this.userManager = userManager;
            this.productManager = productManager;
            this.orderManager = orderManager;
        }

        public List<(CartItem CartItem, Product Product)> CartItems { get; set; } = new List<(CartItem, Product)>();

        [BindProperty]
        public OrderDetailsModel OrderDetailsModel { get; set; }

        public bool OrderPlaced { get; set; } = false;
        public decimal TotalPrice => CartItems.Sum(item => item.Product.GetPriceWithDiscount() * item.CartItem.Quantity);
        public IActionResult? OnGet(string? errorMsg)
        {
            if (!string.IsNullOrEmpty(errorMsg))
            {
                ModelState.AddModelError(string.Empty, errorMsg);
            }

            try
            {
                User? currentUser = GetUserByCookie();

                var cartItems = HttpContext.Session.GetCart();
                CartItems = cartItems.Select(item =>
                {
                    var product = productManager.GetProductInfo(item.ProductId);
                    return (item, product);
                }).ToList();

                OrderDetailsModel = new OrderDetailsModel
                {
                    Address = currentUser.Address ?? string.Empty,
                    City = currentUser.City ?? string.Empty,
                    Country = currentUser.Country ?? string.Empty,
                    PostalCode = currentUser.PostalCode ?? string.Empty
                };
                return Page();
            }
            catch (NullReferenceException e)
            {
                OnGet("Please, log in, or create an account.");
                return Page();
            }

        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                OnGet( "Please fill in all required fields correctly.");
                return Page();
            }

            try
            {
                User? currentUser = GetUserByCookie();
       

                var cartItems = HttpContext.Session.GetCart();
                if (!cartItems.Any())
                {
                    OnGet("Your cart is empty.");
                    return Page();
                }

                var products = cartItems.ToDictionary(
                    item => productManager.GetProductInfo(item.ProductId), 
                    item => item.Quantity 
                );

                var totalAmount = products.Sum(p => p.Key.GetPriceWithDiscount() * p.Value);

                var order = new Order(
                    orderId: 0,
                    customerId: currentUser.Id,
                    creationDate: DateTime.Now,
                    orderStatus: OrderStatus.New,
                    products: products,
                    totalAmount: totalAmount,
                    address: OrderDetailsModel.Address,
                    city: OrderDetailsModel.City,
                    country: OrderDetailsModel.Country,
                    postalCode: OrderDetailsModel.PostalCode
                );

                orderManager.AddOrder(order, currentUser);

                HttpContext.Session.ClearCart(productManager);

                OrderPlaced = true;

                return Page();
            }
            catch (NullReferenceException ex)
            {
                OnGet("Please, log in, or create an account.");
                return Page();
            }
        }

        private User? GetUserByCookie()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var id))
                return null;

            return userManager.GetUserInfo(id);
        }
    }
}
