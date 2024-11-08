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
        public ProductUC()
        {
            InitializeComponent();
            LoadGoogleDriveImage();
        }
        private void LoadGoogleDriveImage()
        {
            pictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
            string googleDriveImageUrl = $"https://drive.google.com/uc?export=view&id=1RXRAsEYdeaHa3IkfW3PQry7w64B8ztuS\r\n";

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
