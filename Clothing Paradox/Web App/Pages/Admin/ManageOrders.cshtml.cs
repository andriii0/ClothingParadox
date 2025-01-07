using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Web_App.Pages.Admin
{
    [Authorize]
    public class ManageOrdersModel : PageModel
    {
        private OrderManager orderManager;

        public List<Order> Orders { get; private set; }

        public string? Notification { get; set; }

        public ManageOrdersModel(OrderManager orderManager)
        {
            this.orderManager = orderManager;
        }

        public void OnGet(string? errorMsg, string? message)
        {
            if (!User.IsInRole(Role.Admin.ToString()) || !User.IsInRole(Role.SalesManager.ToString()))
            {
                RedirectToPage("/Account/Login", new { errorMsg = "You are not admin!." });
            }

            Orders = orderManager.GetAllOrders();

            if (!string.IsNullOrEmpty(errorMsg))
            {
                ModelState.AddModelError(string.Empty, errorMsg);
            }
            if (!string.IsNullOrEmpty(message))
            {
                Notification = message;
            }
        }
        public IActionResult OnPostDeleteOrder(int orderId)
        {
            Order order = orderManager.GetOrderInfo(orderId);
            if (order == null)
            {
                OnGet("Order not found. ",null);
                Orders = orderManager.GetAllOrders(); 
                return Page();
            }

            if (orderManager.DeleteOrder(order))
            {
                OnGet(null , "Order deleted successfully.");
            }
            else
            {
                OnGet("Failed to delete order.",null);
            }

            Orders = orderManager.GetAllOrders();
            return Page(); 
        }

    }
}
