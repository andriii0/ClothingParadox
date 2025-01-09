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
        private int totalPages = 0;
        private int lastPage = 0;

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


        public void LoadPage(int? pageNumber)
        {
            try
            {
                if (pageNumber == null)
                {
                    pageNumber = lastPage;
                }
                else
                {
                    lastPage = pageNumber.Value;
                }
                ProductsPanel.Controls.Clear();

                List<Product> products = productManager.SearchProductsPaged(
                    currentSearch,
                    null,
                    pageNumber.Value * pageSize,
                    pageSize
                );

                int totalProducts = productManager.CountProductsBySearch(currentSearch, null);
                totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);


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
                    var productUC = new ProductUC(product);

                    productUC.ProductClicked += OnProductClicked;

                    int column = i % itemsPerRow;
                    int row = i / itemsPerRow;

                    productUC.Location = new Point(
                        column * (productUC.Width + margin),
                        row * (productUC.Height + margin)
                    );

                    ProductsPanel.Controls.Add(productUC);

                    maxWidth = Math.Max(maxWidth, productUC.Location.X + productUC.Width);
                    totalHeight = Math.Max(totalHeight, productUC.Location.Y + productUC.Height);
                }

                ProductsPanel.AutoScrollMinSize = new Size(maxWidth + margin, totalHeight + margin);

                currentPage = pageNumber.Value;
                UpdatePageComboBox();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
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
        private void UpdatePageComboBox()
        {

            if (PageComboBox.Items.Count != totalPages)
            {
                PageComboBox.Items.Clear();
                for (int i = 0; i < totalPages; i++)
                {
                    PageComboBox.Items.Add(i + 1);
                }
            }
            PageComboBox.SelectedIndex = currentPage;
        }

        private void PageComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedPage = PageComboBox.SelectedIndex;

            if (selectedPage != currentPage) 
            {
                LoadPage(selectedPage);
            }

        }
    }
}