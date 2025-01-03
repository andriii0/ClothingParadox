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
        Control activeButton;

        private User currentUser;

        public MainPageManager(User currentUser, UserManager userManager, LoginForm loginForm, ProductManager productManager, TagManager tagManager, DiscountManager discountManager)
        {
            this.currentUser = currentUser;
            MainPage = new MainPage(currentUser, userManager, loginForm, productManager, tagManager, discountManager);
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

                if (activeButton != null && activeButton != button)
                {
                    activeButton.ForeColor = Color.FromArgb(40, 47, 57);
                }

                activeButton = button; 
            }
        }
    }
}
