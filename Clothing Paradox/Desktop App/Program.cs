using BLLClassLibrary.Interfaces.BLLInterfaces;
using BLLClassLibrary.Interfaces.DALInterfaces;
using BLLClassLibrary.Managers;
using BLLClassLibrary.Strategies;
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
            ITagDAL tagDal = new TagDB();
            UserManager userManager = new UserManager(userDal);
            DiscountStrategyFactory discountStrategyFactory = new DiscountStrategyFactory();
            IDiscountDAL discountDal = new DiscountDB();
            DiscountManager discountManager = new DiscountManager(discountDal, discountStrategyFactory);
            IProductDAL productDal = new ProductDB(tagDal);
            ProductManager productManager = new ProductManager(productDal, discountManager);
            TagManager tagManager = new TagManager(tagDal);

            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm(userManager, productManager, tagManager));
        }
    }
}