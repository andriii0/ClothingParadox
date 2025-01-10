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

            ITagDAL tagDal = new TagDB();
            IProductImageDAL imageDal = new ProductImageDB();
            DiscountStrategyPicker discountStrategyFactory = new DiscountStrategyPicker();
            IDiscountDAL discountDal = new DiscountDB();
            DiscountManager discountManager = new DiscountManager(discountDal, discountStrategyFactory);
            IProductDAL productDal = new ProductDB(tagDal, imageDal, discountDal);
            IOrderDAL orderDal = new OrderDB(productDal);
            IUserDAL userDal = new UserDB(orderDal);
            UserManager userManager = new UserManager(userDal);
            ProductManager productManager = new ProductManager(productDal, imageDal, discountManager);
            TagManager tagManager = new TagManager(tagDal);
            OrderManager orderManager = new OrderManager(orderDal, discountManager);

            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm(userManager, productManager, tagManager, discountManager, orderManager));
        }
    }
}