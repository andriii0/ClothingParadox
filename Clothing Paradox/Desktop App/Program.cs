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
            UserManager userManager = new UserManager(userDal);
            DiscountStrategyFactory discountStrategyFactory = new DiscountStrategyFactory();
            IDiscountDAL discountDal = new DiscountDB();
            DiscountManager discountManager = new DiscountManager(discountDal, discountStrategyFactory);
            IProductDAL productDal = new ProductDB();
            ProductManager productManager = new ProductManager(productDal, discountManager);
            ITagDAL tagDal = new TagDB();
            TagManager tagManager = new TagManager(tagDal);

            //algorithm call
            productManager.ApplyDiscountForLowStockProducts(5, 10, true);

            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm(userManager, productManager, tagManager));
        }
    }
}