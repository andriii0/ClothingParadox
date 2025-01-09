using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using BLLClassLibrary.Managers;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using Microsoft.AspNetCore.Identity;
using Web_App.DTO;

namespace Web_App.Pages.Account
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public RegisterFormModel RegisterFormModel { get; set; }

        private readonly UserManager userManager;

        public RegisterModel(UserManager userManager)
        {
            this.userManager = userManager;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Page();
                }

                if (RegisterFormModel.Password != RegisterFormModel.ConfirmPassword)
                {
                    ModelState.AddModelError(string.Empty, "Passwords do not match.");
                    return Page();
                }

                var newUser = new User(
                    id: 0,
                    name: RegisterFormModel.Name,
                    dateOfBirth: null,
                    phoneNumber: RegisterFormModel.PhoneNumber,
                    email: RegisterFormModel.Email,
                    address: null,
                    city: null,
                    country: null,
                    postalCode: null,
                    passwordHash: string.Empty,
                    passwordSalt: string.Empty,
                    orders: null,
                    role: Role.Customer // standart one
                );
                userManager.AddUser(newUser, RegisterFormModel.Password);

                return RedirectToPage("/Account/Login", new { message = "Registration successful. Please log in with your credentials." });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, "A user with this email already exists or an error occurred while creating the user.");
                return Page();
            }

        }
    }
}