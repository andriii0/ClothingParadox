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

        public ProductUC(Product product)
        {
            InitializeComponent();
            this.product = product;
            LoadProductData();
        }

        private void LoadProductData()
        {
            LoadGoogleDriveImage(product.imageId);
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
    }
}
