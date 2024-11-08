using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;

namespace Desktop_App
{
    public partial class LoginForm : Form
    {
        private UserManager userManager;
        private ProductManager productManager;
        private MainPage mainForm;

        public LoginForm(UserManager userManager, ProductManager productManager)
        {
            InitializeComponent();
            this.userManager = userManager; 
            this.productManager = productManager;
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            string login = LoginTxtBox.Text;
            string password = PasswordTxtBox.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in all the required data");
                return;
            }

            User user = userManager.GetUserInfoByEmail(login);
            if (user == null)
            {
                MessageBox.Show("User not found");
                return;
            }
            if (!userManager.CheckPassword(user.Email, password))
            {
                MessageBox.Show("Incorrect credentials");
                return;
            }

            if (user.Role == Role.Admin || user.Role == Role.SalesManager)
            {
                mainForm = new MainPage(user, userManager, this, productManager);
                mainForm.Show();
                mainForm.LoggedOut += () => PasswordTxtBox.Clear();
                this.Hide();
            }
            
            else if (user.Role == Role.Customer)
            {
                MessageBox.Show("You are not admin, so therefore you can not login into this application");
            }
            else
            {
                MessageBox.Show("Unknown role");
            }
        }
    }
}