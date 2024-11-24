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
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (userManager.CheckIfUserExists(RegisterFormModel.Email))
            {
                ModelState.AddModelError(string.Empty, "A user with this email already exists.");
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
                dateOfBirth: RegisterFormModel.DateOfBirth.HasValue ? DateOnly.FromDateTime(RegisterFormModel.DateOfBirth.Value) : null,
                phoneNumber: RegisterFormModel.PhoneNumber,
                email: RegisterFormModel.Email,
                address: RegisterFormModel.Address,
                passwordHash: string.Empty, 
                orders: null,
                role: Role.Customer // standart one
            );

            if (!userManager.AddUser(newUser, RegisterFormModel.Password))
            {
                ModelState.AddModelError(string.Empty, "Error while creating the user. Please try again.");
                return Page();
            }

            return RedirectToPage("/Account/Login", new { message = "Registration successful. Please log in with your credentials." });
        }

    }
}