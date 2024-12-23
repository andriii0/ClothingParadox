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
        public string? Address { get; set; }
        [Required, DataType(DataType.Date)]
        public DateOnly? DateOfBirth { get; set; }
        [Required, DataType(DataType.PhoneNumber)]
        public string PhoneNumber { get; set; }
        public Role Role { get; set; }

        public ProfileFormModel(){}

        public ProfileFormModel(User user)
        {
            Name = user.Name;
            Email = user.Email;
            Address = string.IsNullOrEmpty(user.Address) ? "No address..." : user.Address;
            DateOfBirth = user.DateOfBirth;
            PhoneNumber = user.PhoneNumber;
            Role = user.Role;
        }
    }
}
