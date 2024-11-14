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
        private TagManager tagManager;

        public event Action<Product> ProductSelected;

        public ProductsForm(ProductManager productManager, TagManager tagManager)
        {
            InitializeComponent();
            this.productManager = productManager;
            this.tagManager = tagManager;
            LoadProducts();
        }

        private void LoadProducts()
        {
            List<Product> products = productManager.GetAllProducts();
            ProductsPanel.Controls.Clear();

            int xOffset = 0;
            int yOffset = 0;
            int margin = 10;
            int itemsPerRow = 2;

            for (int i = 0; i < products.Count && i < 4; i++)
            {
                Product product = products[i];
                ProductUC productUc = new ProductUC(products[i], productManager, tagManager);

                productUc.ProductClicked += OnProductClicked;

                int column = i % itemsPerRow;
                int row = i / itemsPerRow;

                productUc.Location = new Point(column * (productUc.Width + margin), row * (productUc.Height + margin));

                ProductsPanel.Controls.Add(productUc);
            }
        }

        private void OnProductClicked(Product product)
        {
            ProductSelected?.Invoke(product);
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
        }
    }
}