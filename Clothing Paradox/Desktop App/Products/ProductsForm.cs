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

        public event Action<Product> ProductSelected;
        public event Action CreateProduct;

        private int currentPage = 0;
        private string currentSearch = null;
        private const int pageSize = 8;

        public ProductsForm(ProductManager productManager, TagManager tagManager)
        {
            InitializeComponent();
            this.productManager = productManager;
            this.tagManager = tagManager;

            ProductsPanel.AutoScroll = true;

            LoadPage(0);
        }

        private void OnProductClicked(Product product)
        {
            ProductSelected?.Invoke(product);
        }

        private void AddProductBtn_Click(object sender, EventArgs e)
        {
            CreateProduct?.Invoke();
        }

        private void LoadPage(int pageNumber)
        {
            ProductsPanel.Controls.Clear();

            List<Product> products = productManager.SearchProductsPaged(
                currentSearch,
                null,
                pageNumber * pageSize,
                pageSize
            );

            if (products.Count == 0 && pageNumber > 0)
            {
                currentPage--;
                return;
            }

            int margin = 10;
            int itemsPerRow = 2;

            int maxWidth = 0;
            int totalHeight = 0;

            for (int i = 0; i < products.Count; i++)
            {
                Product product = products[i];
                var productUC = new ProductUC(product, productManager, tagManager);

                productUC.ProductClicked += OnProductClicked;

                int column = i % itemsPerRow;
                int row = i / itemsPerRow;

                productUC.Location = new Point(
                    column * (productUC.Width + margin),
                    row * (productUC.Height + margin)
                );

                ProductsPanel.Controls.Add(productUC);

                // Track max width and total height for accurate scroll size
                maxWidth = Math.Max(maxWidth, productUC.Location.X + productUC.Width);
                totalHeight = Math.Max(totalHeight, productUC.Location.Y + productUC.Height);
            }

            currentPage = pageNumber;

            // Calculate AutoScrollMinSize based on max width and total height of the controls
            ProductsPanel.AutoScrollMinSize = new Size(maxWidth + margin, totalHeight + margin);
        }


        public void UpdateSearchAndFilter(string search, bool? isVintage)
        {
            currentSearch = search;
            currentPage = 0;

            ProductsPanel.Controls.Clear();
            LoadPage(0);
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            UpdateSearchAndFilter(SearchTxtBox.Text, null);
        }

        private void PrevPage_Click(object sender, EventArgs e)
        {
            if (currentPage > 0)
            {
                LoadPage(currentPage - 1);
            }
        }

        private void NextPage_Click(object sender, EventArgs e)
        {
            LoadPage(currentPage + 1);
        }
    }
}