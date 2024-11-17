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
using DAL;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;


namespace Desktop_App.Products
{
    public partial class ProductsForm : Form
    {
        private ProductManager productManager;
        private TagManager tagManager;
        private ProductUC productUC;

        public event Action<Product> ProductSelected;
        public event Action CreateProduct;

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

            for (int i = 0; i < products.Count; i++)
            {
                Product product = products[i];
                productUC = new ProductUC(products[i], productManager, tagManager);

                productUC.ProductClicked += OnProductClicked;

                int column = i % itemsPerRow;
                int row = i / itemsPerRow;

                productUC.Location = new Point(column * (productUC.Width + margin), row * (productUC.Height + margin));

                ProductsPanel.Controls.Add(productUC);
            }

            int totalRows = (int)Math.Ceiling(products.Count / (double)itemsPerRow);
            ProductsPanel.AutoScrollMinSize = new Size(0, totalRows * (productUC.Height + margin));

        }

        private void OnProductClicked(Product product)
        {
            ProductSelected?.Invoke(product);
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
        }
        private void AddProductBtn_Click(object sender, EventArgs e)
        {
            CreateProduct?.Invoke();

        }
    }
}