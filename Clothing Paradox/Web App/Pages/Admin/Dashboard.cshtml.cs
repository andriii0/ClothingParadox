using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Web_App.Pages.Admin
{
    [Authorize]
    public class DashboardModel : PageModel
    {
        private ProductManager productManager;
        private UserManager userManager;
        private OrderManager orderManager;

        public int UsersCount { get; set; }
        public int OrdersCount { get; set; }
        public int ProductsCount { get; set; }


        public DashboardModel(ProductManager productManager, UserManager userManager, OrderManager orderManager)
        {
            this.orderManager = orderManager;
            this.productManager = productManager;
            this.userManager = userManager;

        }
        public void OnGet()
        {
            if (!User.IsInRole(Role.Admin.ToString()) || !User.IsInRole(Role.SalesManager.ToString()))
            {
                RedirectToPage("/Account/Login", new { errorMsg = "You are not admin!." });
            }

            UsersCount = userManager.GetUserCount();
            OrdersCount = orderManager.GetOrderCount();
            ProductsCount = productManager.CountProductsBySearch("", null);
        }
    }
}
