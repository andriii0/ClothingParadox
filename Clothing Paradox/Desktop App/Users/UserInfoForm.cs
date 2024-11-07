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


namespace Desktop_App.Users
{
    public partial class UserInfoForm : Form
    {
        private User user;
        private UserManager userManager;

        public UserInfoForm(User user, UserManager userManager)
        {
            InitializeComponent();

            this.user = user;
            this.userManager = userManager;
            RestrictionLbl.Visible = false;
        }

        private void UserInfoForm_Load(object sender, EventArgs e)
        {
            NameTxtBox.Text = user.Name;
            EmailTxtBox.Text = user.Email;
            PhoneTxtBox.Text = user.PhoneNumber;
            AddressTxtBox.Text  = user.Address;

            if (user.Role == Role.Admin)
            {
                RoleLbl.Content = $"Role : Admin";
                RestrictionLbl.Visible = false;

            }
            else if (user.Role == Role.SalesManager) 
            {
                RoleLbl.Content = $"Role : Sales Manager";
                NameTxtBox.ReadOnly = true;
                EmailTxtBox.ReadOnly = true;
                PhoneTxtBox.ReadOnly = true;
                AddressTxtBox.ReadOnly = true;

                RestrictionLbl.Visible = true;
            }
            else
            {
                MessageBox.Show("How the hell u got here???");
            }
        }

    }

}
