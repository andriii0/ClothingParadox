using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using DALClassLibrary;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Web_App.DTO;

namespace Web_App.Pages.Account
{
    [Authorize]
    public class MyOrdersModel : PageModel
    {
        private OrderManager orderManager;
        private UserManager userManager;

        public List<Order> Orders { get; private set; } = new List<Order>();

        public MyOrdersModel(OrderManager orderManager, UserManager userManager)
        {
            this.orderManager = orderManager;
            this.userManager = userManager;
        }

        public IActionResult OnGet()
        {
            try
            {
                User user = GetUserByCookie();
                Orders = user.orders;

                return Page();
            }
            catch (NullReferenceException e)
            {
                return RedirectToPage("/Account/Login",
                    new { errorMsg = "You should be logged in to check your orders!." });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error retrieving orders: {ex.Message}");
                return Page();
            }
        }

        private User? GetUserByCookie()
        {
            int userId;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out userId))
            {
                return null;
            }

            return userManager.GetUserInfo(userId);
        }
    }
}
