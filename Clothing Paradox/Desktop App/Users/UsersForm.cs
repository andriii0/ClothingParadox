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
using Size = System.Drawing.Size;


namespace Desktop_App.Users
{
    public partial class UsersForm : Form
    {

        private User currentUser;
        private UserManager userManager;

        public event Action<User> UserSelected;
        public event Action CreateUser;

        public UsersForm(User user, UserManager userManager)
        {
            InitializeComponent();
            this.currentUser = user;
            this.userManager = userManager;
            LoadUsers();
            UsersPanel.AutoScroll = true;
        }

        public void LoadUsers(string searchText = "")
        {
            try
            {
                List<User> users;

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    users = userManager.GetAllUsers();
                }
                else //search
                {
                    users = userManager.GetAllUsers()
                        .Where(u => u.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                                    u.Email.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                                    u.PhoneNumber.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                                    (u.Address != null && u.Address.Contains(searchText, StringComparison.OrdinalIgnoreCase)) ||
                                    u.Role.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                NothingFoundLbl.Visible = users.Count == 0;

                UsersPanel.Controls.Clear();
                int yOffset = 0;
                foreach (User user in users)
                {
                    UserUC userControl = new UserUC(user);
                    userControl.SetUserData(user);
                    userControl.UserClicked += OnUserClicked;

                    userControl.Location = new Point(0, yOffset);
                    yOffset += userControl.Height + 10;

                    UsersPanel.Controls.Add(userControl);
                }
                UsersPanel.AutoScrollMinSize = new Size(UsersPanel.Width, yOffset);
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

        private void OnUserClicked(User user)
        {
            UserSelected?.Invoke(user);
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {

        }

        private void AddUserBtn_Click(object sender, EventArgs e)
        {
            CreateUser?.Invoke();
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            string searchText = SearchTxtBox.Text.Trim();
            LoadUsers(searchText);
        }
    }

}
