using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Web_App.Pages.Admin
{
    [Authorize]
    public class OrderInfoModel : PageModel
    {
        private readonly OrderManager orderManager;

        public Order Order { get; private set; }

        [BindProperty] public OrderStatus NewOrderStatus { get; set; }

        public string? Notification { get; set; }

        public OrderInfoModel(OrderManager orderManager)
        {
            this.orderManager = orderManager;
        }

        public IActionResult OnGet(int orderId, string? errorMsg, string? message)
        {
            if (!User.IsInRole(Role.Admin.ToString()) || !User.IsInRole(Role.SalesManager.ToString()))
            {
                RedirectToPage("/Account/Login", new { errorMsg = "You are not admin!." });
            }

            try
            {
                Order = orderManager.GetOrderInfo(orderId);
            }
            catch (NullReferenceException e)
            {
                ModelState.AddModelError(string.Empty, "Order not found");
            }

            if (!string.IsNullOrEmpty(errorMsg))
            {
                ModelState.AddModelError(string.Empty, errorMsg);
            }

            if (!string.IsNullOrEmpty(message))
            {
                Notification = message;
            }

            return Page();
        }

        public IActionResult OnPostUpdateStatus(int orderId)
        {
            try
            {
                Order = orderManager.GetOrderInfo(orderId);
            }
            catch (NullReferenceException e)
            {
                ModelState.AddModelError(string.Empty, "Order not found");
            }

            try
            {
                Order.OrderStatus = NewOrderStatus;
                bool updateSuccess = orderManager.UpdateOrder(Order);

                if (!updateSuccess)
                {
                    return OnGet(orderId, "Failed to update order status.", null);
                }

                return OnGet(orderId, null, "Order status updated successfully." );
            }
            catch (Exception ex)
            {
                return OnGet(orderId, ex.Message, null);
            }
        }
    }
}