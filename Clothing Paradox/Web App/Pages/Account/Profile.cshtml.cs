using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using BLLClassLibrary.Enums;

namespace Web_App.Pages.Account
{
    [Authorize]
    public class ProfileModel : PageModel
    {
        private UserManager userManager;

        public User CurrentUser { get; private set; }
        public string UserRole { get; private set; }

        public ProfileModel(UserManager userManager)
        {
            this.userManager = userManager;
        }

        public void OnGet()
        {
            var email = User.Identity.Name;
            CurrentUser = userManager.GetUserInfoByEmail(email);

            if (CurrentUser.Role == Role.Admin || CurrentUser.Role == Role.SalesManager)
            {
                UserRole = CurrentUser.Role.ToString();
            }
            else
            {
                UserRole = "Customer"; 
            }
        }
        public async Task<IActionResult> OnPostLogout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToPage("/Products/MainPage"); 
        }
    }
}
