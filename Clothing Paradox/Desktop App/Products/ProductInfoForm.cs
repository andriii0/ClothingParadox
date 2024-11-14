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
using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;


using System;
using System.Windows.Forms;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using BLLClassLibrary.Enums;
using Size = BLLClassLibrary.Enums.Size;

namespace Desktop_App.Products
{
    public partial class ProductInfoForm : Form
    {
        private Product product;
        private ProductManager productManager;
        private TagManager tagManager;

        private int currentImageIndex = 0;

        public ProductInfoForm(Product product, ProductManager productManager, TagManager tagManager)
        {
            InitializeComponent();
            this.product = product;
            this.productManager = productManager;
            this.tagManager = tagManager;

            LoadProductData();
        }

        private void LoadProductData()
        {
            NameTxtBox.Text = product.Name;
            DescriptionTxtBox.Text = product.Description;
            BrandTxtBox.Text = product.Brand;
            MadeOfTxtBox.Text = product.MadeOf;
            SizeComboBox.DataSource = Enum.GetValues(typeof(Size));
            SizeComboBox.SelectedItem = product.Size;

            if (product is NewProduct newProduct)
            {
                ReleaseDatePicker.Visible = true;
                ReleaseDatePicker.Value = newProduct.ReleaseDate?.ToDateTime(new TimeOnly(0, 0)) ?? DateTime.Now;
                ConditionComboBox.Visible = false;
            }
            else if (product is VintageProduct vintageProduct)
            {
                ConditionComboBox.Visible = true;
                ConditionComboBox.DataSource = Enum.GetValues(typeof(Condition));
                ConditionComboBox.SelectedItem = vintageProduct.Condition;
                ReleaseDatePicker.Visible = false;
            }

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

        private void ApproveChangesBtn_Click(object sender, EventArgs e)
        {
            Product updatedProduct;

            if (product is NewProduct)
            {
                updatedProduct = new NewProduct(
                    collectionName: null, //TODO later on
                    id: product.Id,
                    name: NameTxtBox.Text,
                    brand: BrandTxtBox.Text,
                    description: DescriptionTxtBox.Content,
                    madeOf: MadeOfTxtBox.Text,
                    originCountry: product.OriginCountry,
                    size: (Size)SizeComboBox.SelectedItem,
                    amountInStock: product.AmountInStock,
                    tags: product.Tags,
                    images: product.Images,
                    releaseDate: DateOnly.FromDateTime(ReleaseDatePicker.Value)
                );

            }
            else if (product is VintageProduct)
            {
                updatedProduct = new VintageProduct(
                    condition: (Condition)ConditionComboBox.SelectedItem,
                    id: product.Id,
                    name: NameTxtBox.Text,
                    brand: BrandTxtBox.Text,
                    description: DescriptionTxtBox.Content,
                    madeOf: MadeOfTxtBox.Text,
                    originCountry: product.OriginCountry,
                    size: (Size)SizeComboBox.SelectedItem,
                    amountInStock: product.AmountInStock,
                    tags: product.Tags,
                    images: product.Images,
                    releaseDate: DateOnly.FromDateTime(ReleaseDatePicker.Value)
                );
            }
            else
            {
                MessageBox.Show("Unknown product type.");
                return;
            }

            try
            {
                productManager.UpdateProduct(updatedProduct);
                MessageBox.Show("Product changes have been approved and saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                product = updatedProduct;
                ApproveChangesBtn.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving changes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
