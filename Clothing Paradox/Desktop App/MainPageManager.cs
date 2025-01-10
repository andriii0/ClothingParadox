using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;

namespace Desktop_App
{
    public class MainPageManager
    {
        MainPage MainPage { get; set; }

        private User currentUser;

        public MainPageManager(User currentUser, UserManager userManager, LoginForm loginForm, ProductManager productManager, TagManager tagManager, DiscountManager discountManager, OrderManager orderManager)
        {
            this.currentUser = currentUser;
            MainPage = new MainPage(currentUser, userManager, loginForm, productManager, tagManager, discountManager, orderManager);
        }


        public void ButtonDesign(Form form, Panel pnlNav, Control button)
        {
            MainPage mainPage = (MainPage)Application.OpenForms["MainPage"];
            if (mainPage != null)
            {
                mainPage.Loadform(form);

                pnlNav.Height = button.Height;
                pnlNav.Top = button.Top;
                pnlNav.Left = button.Left;
            }
        }
    }
}
