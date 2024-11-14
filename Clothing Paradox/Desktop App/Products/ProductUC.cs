using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;

namespace Desktop_App.Products
{
    public partial class ProductUC : UserControl
    {
        private Product product;
        private int currentImageIndex = 0;

        public event Action<Product> ProductClicked;

        public ProductUC(Product product, ProductManager productManager, TagManager tagManager)
        {
            InitializeComponent();
            this.product = product;
            LoadProductData();
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void LoadProductData()
        {
            if (product.Images != null && product.Images.Count > 0)
            {
                LoadImage(product.Images[currentImageIndex]);
            }
        }

        private void LoadImage(string imageUrl)
        {
            pictureBox.LoadAsync(imageUrl);
        }

        private void PrevImg_Click(object sender, EventArgs e)
        {
            if (product.Images == null || product.Images.Count == 0) return;

            currentImageIndex = (currentImageIndex - 1 + product.Images.Count) % product.Images.Count;
            LoadImage(product.Images[currentImageIndex]);
        }

        private void NextImg_Click(object sender, EventArgs e)
        {
            if (product.Images == null || product.Images.Count == 0) return;

            currentImageIndex = (currentImageIndex + 1) % product.Images.Count;
            LoadImage(product.Images[currentImageIndex]);
        }

        private void pictureBox_Click(object sender, EventArgs e)
        {
            ProductClicked?.Invoke(product);

        }

        private void ProductUC_Load(object sender, EventArgs e)
        {
        }
    }
}