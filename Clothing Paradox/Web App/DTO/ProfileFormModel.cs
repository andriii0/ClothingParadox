using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;

namespace Web_App.DTO
{
    public class ProfileFormModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
        public Role Role { get; set; }

        public ProfileFormModel(){}

        public ProfileFormModel(User user)
        {
            Name = user.Name;
            Email = user.Email;
            DateOfBirth = user.DateOfBirth;
            PhoneNumber = user.PhoneNumber;
            Role = user.Role;
        }
    }
}
