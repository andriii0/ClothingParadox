using System.ComponentModel.DataAnnotations;

namespace Web_App.DAL
{
    public class LoginFormModel
    {
        [Required(ErrorMessage = "Email is required."), EmailAddress]
        public string Email { get; set; }
        [Required, MinLength(4), DataType(DataType.Password)]
        public string Password { get; set; }

        public LoginFormModel()
        {

        }
    }
}
