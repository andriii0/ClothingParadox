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
        }

        private void LoadProductData()
        {
            if (product.Images != null && product.Images.Count > 0)
            {
                LoadImage(product.Images[currentImageIndex]);
            }
            else
            {
                MessageBox.Show("No images available for this product.");
            }
        }

        private void LoadImage(string imageUrl)
        {
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            try
            {
                pictureBox.LoadAsync(imageUrl);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the image: " + ex.Message);
            }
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
    }
}