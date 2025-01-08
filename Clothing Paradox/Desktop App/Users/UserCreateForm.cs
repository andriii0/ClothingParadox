using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;
using Microsoft.VisualBasic.ApplicationServices;
using User = BLLClassLibrary.Entities.User;

namespace Desktop_App.Users
{
    public partial class UserCreateForm : Form
    {
        private UserManager userManager;
        private Role currentRole = Role.Customer;
        public event Action GoBack;

        public UserCreateForm(UserManager userManager)
        {
            InitializeComponent();
            this.userManager = userManager;

            NameTxtBox.TextChanged += TextBox_TextChanged;
            EmailTxtBox.TextChanged += TextBox_TextChanged;
            PhoneTxtBox.TextChanged += TextBox_TextChanged;
            AddressTxtBox.TextChanged += TextBox_TextChanged;
            CityTxtBox.TextChanged += TextBox_TextChanged;
            CountryTxtBox.TextChanged += TextBox_TextChanged;
            PostalCodeTxtBox.TextChanged += TextBox_TextChanged;
            PasswordTxtBox.TextChanged += TextBox_TextChanged;

            ApproveChangesBtn.Visible = false;
        }

        private void UserCreateForm_Load(object sender, EventArgs e)
        {
            NameTxtBox.Clear();
            EmailTxtBox.Clear();
            PhoneTxtBox.Clear();
            AddressTxtBox.Clear();
            CityTxtBox.Clear();
            CountryTxtBox.Clear();
            PostalCodeTxtBox.Clear();
            PasswordTxtBox.Clear();
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            CheckForChanges();
        }

        private void ApproveChangesBtn_Click(object sender, EventArgs e)
        {
            CreateUser();
        }

        private bool CreateUser()
        {
            try
            {
                if (!userManager.ValidateEmail(EmailTxtBox.Text))
                {
                    MessageBox.Show("Please enter a valid email address.");
                    return false;
                }

                if (PasswordTxtBox.Text.Length < 4)
                {
                    MessageBox.Show("Password must be at least 4 characters long.");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(NameTxtBox.Text) ||
                    string.IsNullOrWhiteSpace(EmailTxtBox.Text) ||
                    string.IsNullOrWhiteSpace(PasswordTxtBox.Text))
                {
                    MessageBox.Show("Please fill in all required fields, including a password.");
                    return false;
                }

                var newUser = new User(
                    id: 0,
                    name: NameTxtBox.Text,
                    dateOfBirth: null,
                    phoneNumber: PhoneTxtBox.Text,
                    email: EmailTxtBox.Text,
                    address: AddressTxtBox.Text,
                    city: CityTxtBox.Text,
                    country: CountryTxtBox.Text,
                    postalCode: PostalCodeTxtBox.Text,
                    passwordHash: "", // Password is hashed in userManager.AddUser method
                    passwordSalt: "", //same with hash
                    orders: null,
                    role: Role.Customer // by default
                );

                bool isUserCreated = userManager.AddUser(newUser, PasswordTxtBox.Text);

                if (isUserCreated)
                {
                    MessageBox.Show("New user created successfully.");
                    GoBack.Invoke();
                    return true;
                }
                else
                {
                    MessageBox.Show("Failed to create user.");
                    return false;
                }
            }
            catch (InvalidOperationException e)
            {
                MessageBox.Show(e.Message);
                return false;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                return false;
            }
        }
        private void CheckForChanges()
        {
            bool hasChanges = !string.IsNullOrWhiteSpace(NameTxtBox.Text) &&
                              !string.IsNullOrWhiteSpace(EmailTxtBox.Text) &&
                              !string.IsNullOrWhiteSpace(PasswordTxtBox.Text);

            ApproveChangesBtn.Visible = hasChanges;
        }

        private void GoBackBtn_Click(object sender, EventArgs e)
        {
            GoBack.Invoke();
        }
    }
}

