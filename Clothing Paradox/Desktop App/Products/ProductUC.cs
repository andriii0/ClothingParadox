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

namespace Desktop_App.Products
{
    public partial class ProductUC : UserControl
    {
        private Product product;
        private int currentImageIndex = 0;

        public ProductUC(Product product)
        {
            InitializeComponent();
            this.product = product;
            LoadProductData();

            // Add click event handlers for the navigation buttons
            PrevImg.Click += PrevImg_Click;
            NextImg.Click += NextImg_Click;
        }

        private void LoadProductData()
        {
            if (product.Images != null && product.Images.Any())
            {
                // Load the first image initially
                LoadGoogleDriveImage(product.Images[currentImageIndex]);
            }
        }

        private void LoadGoogleDriveImage(string imageId)
        {
            pictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
            string googleDriveImageUrl = $"https://drive.google.com/uc?export=view&id={imageId}";

            try
            {
                pictureBox.LoadAsync(googleDriveImageUrl);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the image: " + ex.Message);
            }
        }

        private void ShowNextImage()
        {
            if (product.Images == null || product.Images.Count == 0) return;

            currentImageIndex = (currentImageIndex + 1) % product.Images.Count;
            LoadGoogleDriveImage(product.Images[currentImageIndex]);
        }

        private void ShowPreviousImage()
        {
            if (product.Images == null || product.Images.Count == 0) return;

            currentImageIndex = (currentImageIndex - 1 + product.Images.Count) % product.Images.Count;
            LoadGoogleDriveImage(product.Images[currentImageIndex]);
        }

        private void PrevImg_Click(object sender, EventArgs e)
        {
            ShowPreviousImage();
        }

        private void NextImg_Click(object sender, EventArgs e)
        {
            ShowNextImage();
        }

        private void pictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"{product.Name}, {product.Size}");
        }
    }
}