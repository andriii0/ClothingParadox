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
    public class ProfileModel : PageModel
    {
        [BindProperty] public ProfileFormModel ProfileFormModel { get; set; }

        private UserManager userManager;

        public ProfileModel(UserManager userManager)
        {
            this.ProfileFormModel = new ProfileFormModel();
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

        public IActionResult OnGet()
        {
            User? user = this.GetUserByCookie();

            if (user == null)
                return RedirectToPage("/Account/Login", new { errorMsg = "Please, log in to see your profile" });

            this.ProfileFormModel.Name = user.Name;
            this.ProfileFormModel.Email = user.Email;
            this.ProfileFormModel.DateOfBirth = user.DateOfBirth;
            this.ProfileFormModel.PhoneNumber = user.PhoneNumber;
            this.ProfileFormModel.Role = user.Role;

            return Page();
        }

        public async Task<IActionResult> OnPostLogout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToPage("/Products/Index");
        }
    }
}
