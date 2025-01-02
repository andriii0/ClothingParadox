using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Web_App.DTO;
using Web_App.Helpers;

namespace Web_App.Pages.Orders
{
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

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        [BindProperty]
        public OrderDetailsModel OrderDetailsModel { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;
        public bool OrderPlaced { get; set; } = false;

        public void OnGet()
        {
            User? currentUser = GetUserByCookie();
            if (currentUser == null)
            {
                ErrorMessage = "User is not authenticated.";
                return;
            }

            // Конвертация товаров из корзины в OrderItems
            var cartItems = HttpContext.Session.GetCart();
            OrderItems = cartItems.Select(item =>
            {
                var product = productManager.GetProductInfo(item.ProductId);
                return new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    PriceAtOrderTime = product.GetPriceWithDiscount(),
                    OrderDate = DateTime.Now
                };
            }).ToList();

            // Заполнение данных пользователя
            OrderDetailsModel = new OrderDetailsModel
            {
                Address = currentUser.Address ?? string.Empty,
                City = currentUser.City ?? string.Empty,
                Country = currentUser.Country ?? string.Empty,
                PostalCode = currentUser.PostalCode ?? string.Empty
            };
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "Please fill in all required fields correctly.";
                return Page();
            }

            User? currentUser = GetUserByCookie();
            if (currentUser == null)
            {
                ErrorMessage = "User is not authenticated.";
                return Page();
            }

            // Проверка наличия товаров
            if (!OrderItems.Any())
            {
                ErrorMessage = "Your cart is empty.";
                return Page();
            }

            // Создание заказа
            var order = new Order(
                orderId: 0,
                customerId: currentUser.Id,
                creationDate: DateTime.Now,
                orderStatus: OrderStatus.New,
                products: OrderItems.ToDictionary(item => item.ProductId, item => item.Quantity),
                totalAmount: OrderItems.Sum(item => item.PriceAtOrderTime * item.Quantity),
                address: OrderDetailsModel.Address,
                city: OrderDetailsModel.City,
                country: OrderDetailsModel.Country,
                postalCode: OrderDetailsModel.PostalCode
            );

            orderManager.AddOrder(order, currentUser);

            // Очистка корзины
            HttpContext.Session.ClearCart(productManager);

            OrderPlaced = true;
            ErrorMessage = string.Empty;

            return Page();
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
