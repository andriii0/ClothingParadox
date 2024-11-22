using System.Data.SqlClient;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;

namespace Desktop_App
{
    public partial class LoginForm : Form
    {
        private UserManager userManager;
        private ProductManager productManager;
        private TagManager tagManager;

        private MainPage mainForm;
        private bool DebugMode = true;

        public LoginForm(UserManager userManager, ProductManager productManager, TagManager tagManager)
        {
            InitializeComponent();
            this.userManager = userManager; 
            this.productManager = productManager;
            this.tagManager = tagManager;

            if (DebugMode == true)
            {
                LoginTxtBox.Text = "test1";
                PasswordTxtBox.Text = "test1";
            }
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

            //exception handling for not connected db
            try
            {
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
                    mainForm = new MainPage(user, userManager, this, productManager, tagManager);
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
            catch (Exception ex)
            {
                MessageBox.Show("You are not connected to VPN. Please, before using the application, ensure u are connected to CiscoVPN");
            }
        }
    }
}