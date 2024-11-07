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
using BLLClassLibrary.Managers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;


namespace Desktop_App.Users
{
    public partial class UsersForm : Form
    {

        private User currentUser;
        private UserManager userManager;

        public event Action<User> UserSelected;

        public UsersForm(User user, UserManager userManager)
        {
            InitializeComponent();
            this.currentUser = user;
            this.userManager = userManager;
            LoadUsers();
            UsersPanel.AutoScroll = true;
        }

        private void LoadUsers()
        {
            List<User> users = userManager.GetAllUsers();

            UsersPanel.Controls.Clear();

            foreach (User user in users)
            {
                Users userControl = new Users(user);
                userControl.SetUserData(user);
                userControl.UserClicked += OnUserClicked;

                UsersPanel.Controls.Add(userControl);
            }
        }

        private void SearchBtn_Load(object sender, EventArgs e)
        {

        }

        private void OnUserClicked(User user)
        {
            UserSelected?.Invoke(user);
        }
    }

}
