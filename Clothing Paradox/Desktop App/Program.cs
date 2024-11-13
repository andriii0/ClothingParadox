using BLLClassLibrary.Interfaces.DALInterfaces;
using BLLClassLibrary.Managers;
using DAL;
using DALClassLibrary;

namespace Desktop_App
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            IUserDAL userDal = new UserDB();
            UserManager userManager = new UserManager(userDal);
            IProductDAL productDal = new ProductDB();
            ProductManager productManager = new ProductManager(productDal);
            ITagDAL tagDal = new TagDB();
            TagManager tagManager = new TagManager(tagDal);

            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm(userManager, productManager, tagManager));
        }
    }
}