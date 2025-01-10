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
using Desktop_App.Dashboards;
using Desktop_App.Products;
using Desktop_App.Templates;
using Desktop_App.Users;


namespace Desktop_App
{
    public partial class MainPage : Form
    {
        private Point lastLocation;
        private User currentUser;
        private UserManager userManager;
        private ProductManager productManager;
        private TagManager tagManager;
        private DiscountManager discountManager;
        private OrderManager orderManager;

        private MainPageManager buttonDesigner;
        public event Action LoggedOut;

        //pages with saved state
        private LoginForm loginForm;
        private UsersForm usersForm;
        private ProductsForm productsForm;

        public MainPage(User currentUser, UserManager userManager, LoginForm loginForm, ProductManager productManager, TagManager tagManager, DiscountManager discountManager, OrderManager orderManager)
        {
            InitializeComponent();
            MainPanel.Height = BtnUsers.Height;
            MainPanel.Top = BtnUsers.Top;
            MainPanel.Left = BtnUsers.Left;
            this.currentUser = currentUser;
            this.userManager = userManager;
            this.productManager = productManager;
            this.tagManager = tagManager;
            this.discountManager = discountManager;
            this.orderManager = orderManager;

            this.loginForm = loginForm;
        }


        public void Loadform(object Form)
        {
            if (this.MainPanel.Controls.Count > 0)
                this.MainPanel.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.MainPanel.Controls.Add(f);
            this.MainPanel.Tag = f;
            f.Show();
        }

        private void TopBarPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                int dx = e.X - lastLocation.X;
                int dy = e.Y - lastLocation.Y;
                this.Location = new Point(this.Left + dx, this.Top + dy);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void BtnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)

                this.WindowState = FormWindowState.Maximized;

            else
                this.WindowState = FormWindowState.Normal;

        }

        private void MinimizeBtn_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void TopBarPanel_MouseDown(object sender, MouseEventArgs e)
        {
            lastLocation = e.Location;
        }

        private void MainPage_Load(object sender, EventArgs e)
        {
            buttonDesigner = new MainPageManager(currentUser, userManager, loginForm, productManager, tagManager, discountManager, orderManager);
            WelcomeLbl.Text = $"Welcome, {currentUser.Name}";
            DashboardBtn_Click(sender, e);
        }
        private void BtnUsers_Click(object sender, EventArgs e)
        {
            usersForm = new UsersForm(userManager);
            GoBackFromUserInfo();
        }

        private void BtnProducts_Click(object sender, EventArgs e)
        {
            GoBackFromProductInfo();
        }

        private void DashboardBtn_Click(object sender, EventArgs e)
        {
            DashboardForm dashboardForm = new DashboardForm(orderManager, productManager, userManager);

            buttonDesigner.ButtonDesign(dashboardForm, PnlNav, BtnUsers);
        }

        private void MainPage_Resize(object sender, EventArgs e)
        {
            this.ControlBox = true;
        }

        private void OnProductSelected(Product selectedProduct)
        {
            ProductInfoForm productInfoForm = new ProductInfoForm(selectedProduct, productManager, tagManager);
            productInfoForm.GoBackToProducts += GoBackFromProductInfo;

            buttonDesigner.ButtonDesign(productInfoForm, PnlNav, BtnUsers);
        }

        private void OnUserSelected(User selectedUser)
        {
            UserInfoForm userInfoForm = new UserInfoForm(selectedUser, userManager, currentUser);
            userInfoForm.GoBackToUsers += GoBackFromUserInfo;
            userInfoForm.UserDeleted += UserDeleted;

            buttonDesigner.ButtonDesign(userInfoForm, PnlNav, BtnUsers);
        }

        private void UserDeleted()
        {
            usersForm.LoadUsers();
            GoBackFromUserInfo();
        }
        private void GoBackFromUserInfo()
        {
            usersForm.UserSelected += OnUserSelected;
            usersForm.CreateUser += CreateUser;
            buttonDesigner.ButtonDesign(usersForm, PnlNav, BtnUsers);
        }

        private void GoBackFromProductInfo()
        {
            if (productsForm == null)
            {
                productsForm = new ProductsForm(productManager, tagManager);
                productsForm.ProductSelected += OnProductSelected;
                productsForm.CreateProduct += CreateProduct;
            }
            productsForm.LoadPage(null);
            buttonDesigner.ButtonDesign(productsForm, PnlNav, BtnUsers);
        }



        private void CreateUser()
        {
            if (currentUser.Role == Role.Admin)
            {
                UserCreateForm userCreateForm = new UserCreateForm(userManager);
                userCreateForm.GoBack += UserDeleted;

                buttonDesigner.ButtonDesign(userCreateForm, PnlNav, BtnUsers);
            }
            else
            {
                MessageBox.Show("You don`t have rights to create users!");
            }
        }

        private void CreateProduct()
        {
            ProductCreateForm productCreateForm = new ProductCreateForm(productManager, tagManager, discountManager);
            productCreateForm.GoBackToProducts += GoBackFromProductInfo;

            buttonDesigner.ButtonDesign(productCreateForm, PnlNav, BtnUsers);
        }

        private void LogOutBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            loginForm.Show();
            currentUser = null;
            LoggedOut?.Invoke();
        }

        private void TagsBtn_Click(object sender, EventArgs e)
        {
            TagsForm tagsForm = new TagsForm(tagManager);

            buttonDesigner.ButtonDesign(tagsForm, PnlNav, TagsBtn);
        }
    }
}
