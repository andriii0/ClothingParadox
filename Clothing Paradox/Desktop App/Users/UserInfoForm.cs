using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;
using Microsoft.VisualBasic;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static CuoreUI.Drawing.EasingFunctions;


namespace Desktop_App.Users
{
    public partial class UserInfoForm : Form
    {
        private User user;
        private User currentUser;
        private UserManager userManager;
        private Role originalRole;

        public event Action GoBackToUsers;
        public event Action UserDeleted;

        public UserInfoForm(User user, UserManager userManager, User currentUser)
        {
            InitializeComponent();

            try
            {
                this.user = userManager.GetUserInfo(user.Id);
                this.currentUser = currentUser;
                this.userManager = userManager;
                this.originalRole = user.Role;

                RestrictionLbl.Visible = false;
                ApproveChangesBtn.Visible = false;
                DeleteUserBtn.Visible = false;
                DeleteBorder.Visible = false;

                NameTxtBox.TextChanged += TextBox_TextChanged;
                EmailTxtBox.TextChanged += TextBox_TextChanged;
                CountryTxtBox.TextChanged += TextBox_TextChanged;
                PostalCodeTxtBox.TextChanged += TextBox_TextChanged;
                CityTxtBox.TextChanged += TextBox_TextChanged;
                PhoneTxtBox.TextChanged += TextBox_TextChanged;
                AddressTxtBox.TextChanged += TextBox_TextChanged;
            }
            catch (InvalidOperationException e)
            {
                MessageBox.Show(e.Message);
            }

        }

        private void UserInfoForm_Load(object sender, EventArgs e)
        {
            NameTxtBox.Text = user.Name;
            EmailTxtBox.Text = user.Email;
            PhoneTxtBox.Text = user.PhoneNumber;
            AddressTxtBox.Text = user.Address;
            CityTxtBox.Text = user.City;
            CountryTxtBox.Text = user.Country;
            PostalCodeTxtBox.Text = user.PostalCode;

            if (currentUser.Role == Role.Admin)
            {
                RestrictionLbl.Visible = false;
                DeleteUserBtn.Visible = true;
                DeleteBorder.Visible = true;
            }
            else if (currentUser.Role == Role.SalesManager)
            {
                NameTxtBox.ReadOnly = true;
                EmailTxtBox.ReadOnly = true;
                PhoneTxtBox.ReadOnly = true;
                AddressTxtBox.ReadOnly = true;
                CityTxtBox.ReadOnly = true;
                CountryTxtBox.ReadOnly = true;
                PostalCodeTxtBox.ReadOnly = true;

                RestrictionLbl.Visible = true;
            }
            else
            {
                MessageBox.Show("How the hell u got here???");
            }

            RoleLbl.Content = $"Role : {user.Role.ToString()}";

            OrdersLbl.Content = $"{user.orders.Count}";
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            CheckForChanges();
        }

        private void ApproveChangesBtn_Click(object sender, EventArgs e)
        {
            UpdateUser();
        }

        private void UpdateUser()
        {
            try
            {
                user.Name = NameTxtBox.Text;
                user.Email = EmailTxtBox.Text;
                user.PhoneNumber = PhoneTxtBox.Text;
                user.Address = AddressTxtBox.Text;
                user.City = CityTxtBox.Text;
                user.Country = CountryTxtBox.Text;
                user.PostalCode = PostalCodeTxtBox.Text;

                userManager.UpdateUser(user);

                MessageBox.Show("User information updated successfully.");

                ApproveChangesBtn.Visible = false;
                originalRole = user.Role;
            }
            catch (InvalidOperationException e)
            {
                MessageBox.Show(e.Message);
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void RoleLbl_Click(object sender, EventArgs e)
        {
            // Admin cannot change their own role
            if (currentUser.Id == user.Id)
            {
                MessageBox.Show("You cannot change your own role.");
                return;
            }

            if (currentUser.Role == Role.SalesManager)
            {
                MessageBox.Show("You do not have rights to change roles.");
                return;
            }

            user.Role = (Role)(((int)user.Role + 1) % Enum.GetValues(typeof(Role)).Length);
            UpdateRoleLabel();
            CheckForChanges();
        }

        private void UpdateRoleLabel()
        {
            RoleLbl.Content = $"Role : {user.Role}";
        }

        private void CheckForChanges()
        {
            bool hasChanges = NameTxtBox.Text != user.Name ||
                              EmailTxtBox.Text != user.Email ||
                              PhoneTxtBox.Text != user.PhoneNumber ||
                              AddressTxtBox.Text != user.Address ||
                              CityTxtBox.Text != user.City ||
                              CountryTxtBox.Text != user.Country ||
                              PostalCodeTxtBox.Text != user.PostalCode ||
                              user.Role != originalRole;

            ApproveChangesBtn.Visible = hasChanges;
        }

        private void GoBackBtn_Click(object sender, EventArgs e)
        {
            GoBackToUsers?.Invoke();
        }

        private void DeleteUserBtn_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to delete this user?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = userManager.DeleteUser(user);
                    if (success)
                    {
                        MessageBox.Show("User was successfully deleted!");
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete the user. Please try again.");
                    }

                    UserDeleted?.Invoke();
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

    }
}
