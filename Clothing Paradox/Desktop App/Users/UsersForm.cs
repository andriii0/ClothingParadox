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

            int yOffset = 0;
            foreach (User user in users)
            {
                Users userControl = new Users(user);
                userControl.SetUserData(user);
                userControl.UserClicked += OnUserClicked;

                // Устанавливаем положение каждого элемента по вертикали с отступом
                userControl.Location = new Point(0, yOffset);
                yOffset += userControl.Height + 10; // 10 - отступ между элементами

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
