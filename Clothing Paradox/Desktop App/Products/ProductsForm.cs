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
using System.Windows.Forms.VisualStyles;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;


namespace Desktop_App.Products
{
    public partial class ProductsForm : Form
    {
        private ProductManager productManager;

        public ProductsForm(ProductManager productManager)
        {
            InitializeComponent();
            this.productManager = productManager;

            LoadProducts();
        }

        private void LoadProducts()
        {
            List<Product> products = productManager.GetAllProducts();

            foreach (var product in products)
            {
                ProductUC productUc = new ProductUC(product);
                ProductsPanel.Controls.Add(productUc);
            }
        }
    }
}