using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using BLLClassLibrary.Enums;
using System.Security.Claims;
using Web_App.DTO;

namespace Web_App.Pages.Account
{
    [Authorize]
    public class ProfileModel : PageModel
    {
        [BindProperty] public ProfileFormModel ProfileFormModel { get; set; }

        private UserManager userManager;

        public ProfileModel(UserManager userManager)
        {
            this.userManager = userManager;
        }

        private User? GetUserByCookie()
        {
            int id;

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out id))
                return null;

            return this.userManager.GetUserInfo(id);
        }

        public IActionResult OnGet(string? message)
        {
            User? user = this.GetUserByCookie();

            this.ProfileFormModel = new ProfileFormModel(user);

            if (!string.IsNullOrEmpty(message))
            {
                ModelState.AddModelError(string.Empty, message); 
            }

            return Page();
        }

        public async Task<IActionResult> OnPostLogout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToPage("/Products/Index");
        }
    }
}
