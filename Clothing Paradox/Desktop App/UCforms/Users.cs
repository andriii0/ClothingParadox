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

namespace Desktop_App.UCforms
{
    public partial class Users : UserControl
    {
        public Users()
        {
            InitializeComponent();
        }

        public void SetUserData(User user)
        {
            NameLabel.Content = user.Name;
            AddressLabel.Content = user.Address;
            PhoneNumberLabel.Content = user.PhoneNumber;
            if (user is Employee employee)
            {
                if (employee.Role == Role.Admin)
                {
                    RoleLabel.Content = "Owner";
                }
                else
                {
                    RoleLabel.Content = "Sales Manager";
                }
            }
            else
            {
                RoleLabel.Content = "Customer";
            }
        }
    }
}
