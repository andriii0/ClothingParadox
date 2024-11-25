using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using Microsoft.VisualBasic.ApplicationServices;
using User = BLLClassLibrary.Entities.User;

namespace Desktop_App.Users
{
    public partial class UserUC : UserControl
    {
        public event Action<User> UserClicked;
        private User user;

        public UserUC(User user)
        {
            InitializeComponent();
            this.user = user;
        }

        public void SetUserData(User user)
        {
            NameLabel.Content = user.Name;
            AddressLabel.Content = user.Address ?? "No address";
            PhoneNumberLabel.Content = user.PhoneNumber ?? "No phone";
            if (user.Role == Role.Admin)
            {
                RoleLabel.Content = "Admin";
            }

            else if (user.Role == Role.SalesManager)
            {
                RoleLabel.Content = "Sales Manager";
            }
            else
            {
                RoleLabel.Content = "Customer";
            }
        }

        private void InfoButton_Click(object sender, EventArgs e)
        {
            UserClicked?.Invoke(user);
        }
    }
}
