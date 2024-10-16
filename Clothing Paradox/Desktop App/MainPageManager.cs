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

        public MainPageManager(User currentUser, UserManager userManager)
        {
            this.currentUser = currentUser;
            MainPage = new MainPage(currentUser, userManager);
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
                    activeButton.BackColor = Color.FromArgb(47, 36, 58);
                }

                button.BackColor = Color.FromArgb(46, 51, 73);
                activeButton = button; 
            }
        }
    }
}
