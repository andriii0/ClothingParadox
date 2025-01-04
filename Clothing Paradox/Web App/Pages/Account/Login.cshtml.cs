using System.Security.Claims;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_App.DAL;

namespace Web_App.Pages.Account
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public LoginFormModel LoginFormModel { get; set; }

        private UserManager userManager;

        public string? Notification { get; set; }

        public LoginModel(UserManager userManager)
        {
            this.userManager = userManager;
        }

        public void OnGet(string? errorMsg, string? message)
        {
            if (!string.IsNullOrEmpty(errorMsg))
            {
                ModelState.AddModelError(string.Empty, errorMsg);
            }
            if (!string.IsNullOrEmpty(message))
            {
                Notification = message;
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                foreach (var modelStateKey in ModelState.Keys)
                {
                    var value = ModelState[modelStateKey];
                    var errors = value.Errors.Select(e => e.ErrorMessage).ToList();
                }

                ModelState.AddModelError(string.Empty, "Email and password are required.");
                return Page();
            }

            try
            {
                var user = userManager.GetUserInfoByEmail(LoginFormModel.Email, LoginFormModel.Password);
            

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties { IsPersistent = true };

            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);
            return RedirectToPage("Profile", new { message = "Logged in successfully." });
            }
            catch (NullReferenceException)
            {
                ModelState.AddModelError(string.Empty, "Invalid password or User does not exist.");
                return Page();
            }
        }
    }
}
