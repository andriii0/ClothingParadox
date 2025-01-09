using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Web_App.DTO;

namespace Web_App.Pages.Account
{
    [Authorize]
    public class UpdateProfileModel : PageModel
    {
        private readonly UserManager userManager;

        [BindProperty] public ProfileFormModel ProfileFormModel { get; set; }

        [BindProperty] public string? CurrentPassword { get; set; }

        [BindProperty, DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        [BindProperty, DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        public string? ConfirmNewPassword { get; set; }

        private User user;

        public UpdateProfileModel(UserManager userManager)
        {
            this.userManager = userManager;
        }

        private User GetUserByCookie()
        {
            int id;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out id))
                return null;

            return this.userManager.GetUserInfo(id);
        }

        public IActionResult OnGet(string? errorMsg)
        {
            if (!string.IsNullOrEmpty(errorMsg))
            {
                ModelState.AddModelError(string.Empty, errorMsg);
                return Page();
            }

            try
            {
                user = GetUserByCookie();

                ProfileFormModel = new ProfileFormModel(user);
                return Page();
            }
            catch (NullReferenceException e)
            {
                return RedirectToPage("/Account/Login");
            }
        }

        public IActionResult OnPost()
        {
            user = GetUserByCookie();

            user.Name = ProfileFormModel.Name;
            user.Email = ProfileFormModel.Email;
            user.PhoneNumber = ProfileFormModel.PhoneNumber;
            user.DateOfBirth = ProfileFormModel.DateOfBirth;
            user.Address = ProfileFormModel.Address;
            user.City = ProfileFormModel.City;
            user.Country = ProfileFormModel.Country;
            user.PostalCode = ProfileFormModel.PostalCode;

            try
            {
                bool isUpdated;
                if (!string.IsNullOrEmpty(NewPassword))
                {
                    isUpdated = userManager.UpdateUser(user, CurrentPassword, NewPassword);
                    if (!isUpdated)
                    {
                        ModelState.AddModelError(string.Empty, "Current password is incorrect.");
                        return Page();
                    }
                }
                else
                {
                    isUpdated = userManager.UpdateUser(user, CurrentPassword);
                    if (!isUpdated)
                    {
                        ModelState.AddModelError(string.Empty, "Failed to update profile. Current password may be incorrect");
                        return Page();
                    }
                }

                return RedirectToPage("Profile", new { message = "Profile updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                OnGet(errorMsg: ex.Message);
                return Page();
            }

        }
    }
}