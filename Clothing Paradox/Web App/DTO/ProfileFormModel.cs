using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using System.ComponentModel.DataAnnotations;

namespace Web_App.DTO
{
    public class ProfileFormModel
    {
        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [RegularExpression(@"^\+?[1-9]\d{1,14}$", ErrorMessage = "Invalid phone number format.")]
        public string? PhoneNumber { get; set; }

        [DataType(DataType.Date)]
        public DateOnly? DateOfBirth { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? Country { get; set; }

        public string? PostalCode { get; set; }

        public Role Role { get; set; }

        public ProfileFormModel() { }

        public ProfileFormModel(User user)
        {
            Name = user.Name;
            Email = user.Email;
            PhoneNumber = user.PhoneNumber;
            DateOfBirth = user.DateOfBirth;
            Address = user.Address;
            City = user.City;
            Country = user.Country;
            PostalCode = user.PostalCode;
            Role = user.Role;
        }
    }
}