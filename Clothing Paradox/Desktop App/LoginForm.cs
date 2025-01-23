using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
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
        private DiscountManager discountManager;
        private OrderManager orderManager;

        private MainPage mainForm;
        private bool DebugMode = false;

        public LoginForm(UserManager userManager, ProductManager productManager, TagManager tagManager, DiscountManager discountManager, OrderManager orderManager)
        {
            InitializeComponent();
            this.userManager = userManager; 
            this.productManager = productManager;
            this.tagManager = tagManager;
            this.discountManager = discountManager;
            this.orderManager = orderManager;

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
                User user = userManager.GetUserInfoByEmail(login, password);

                if (user == null)
                {
                    MessageBox.Show("Email is incorrect or user does not exists");
                    return;
                }

                if (user.Role == Role.Admin || user.Role == Role.SalesManager)
                {
                    mainForm = new MainPage(user, userManager, this, productManager, tagManager, discountManager, orderManager);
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
            catch (NullReferenceException ex)
            {
                MessageBox.Show("User not found or Incorrect credentials");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}