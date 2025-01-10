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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;


namespace Desktop_App.Dashboards
{
    public partial class DashboardForm : Form
    {
        private OrderManager orderManager;
        private ProductManager productManager;
        private UserManager userManager;

        public DashboardForm(OrderManager orderManager, ProductManager productManager, UserManager userManager)
        {
            InitializeComponent();

            this.productManager = productManager;
            this.userManager = userManager;
            this.orderManager = orderManager;
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            int UsersCount = userManager.GetUserCount();
            int OrdersCount = orderManager.GetOrderCount();
            int ProductsCount = productManager.CountProductsBySearch("", null);

            OrdersLbl.Content = OrdersCount.ToString();
            UsersLbl.Content = UsersCount.ToString();
            ProductsLbl.Content = ProductsCount.ToString();
        }
    }

}
