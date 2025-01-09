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
using System.Security.Policy;
using Desktop_App.Tags;

namespace Desktop_App.Products
{
    public partial class ProductInfoForm : Form
    {
        private Product product;
        private ProductManager productManager;
        private TagManager tagManager;

        private List<Size> sizes;
        private List<Condition> conditions;

        private int currentImageIndex = 0;
        private int currentSizeIndex = 0;
        private int currentConditionIndex = 0;

        public event Action GoBackToProducts;

        private bool isLoadingData = false;
        private bool tagsChanged = false;


        public ProductInfoForm(Product product, ProductManager productManager, TagManager tagManager)
        {
            InitializeComponent();
            this.product = product;
            this.productManager = productManager;
            this.tagManager = tagManager;

            sizes = Enum.GetValues(typeof(Size)).Cast<Size>().ToList();
            currentSizeIndex = sizes.IndexOf(product.Size);

            conditions = Enum.GetValues(typeof(Condition)).Cast<Condition>().ToList();
            if (product is VintageProduct vintageProduct)
            {
                currentConditionIndex = conditions.IndexOf(vintageProduct.Condition);
            }

            NameTxtBox.TextChanged += TextBox_TextChanged;
            DescriptionTxtBox.TextChanged += TextBox_TextChanged;
            BrandTxtBox.TextChanged += TextBox_TextChanged;
            MadeOfTxtBox.TextChanged += TextBox_TextChanged;
            ReleaseDatePicker.ValueChanged += TextBox_TextChanged;
            PriceNumeric.ValueChanged += TextBox_TextChanged;
            CollectionNameTxtBox.TextChanged += CollectionNameTxtBox_TextChanged;
            OriginTxtBox.TextChanged += OriginTxtBox_TextChanged;
            IsVintageCheckBox.CheckedChanged += IsVintageCheckBox_CheckedChanged;
            StockNumeric.ValueChanged += StockNumeric_ValueChanged;

            ConditionLbl.BringToFront();
            CollectionNameLbl.SendToBack();

            ApproveChangesBtn.Visible = false;
        }

        private void CollectionNameTxtBox_TextChanged(object sender, EventArgs e)
        {
            if (isLoadingData) return;
            ApproveChangesBtn.Visible = true;
            CollectionNameLbl.Content = $"Collection - {CollectionNameTxtBox.Text}";
        }

        private void IsVintageCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (IsVintageCheckBox.Checked && !(product is VintageProduct))
            {
                product = new VintageProduct(
                    condition: conditions[currentConditionIndex],
                    id: product.Id,
                    name: product.Name,
                    brand: product.Brand,
                    description: product.Description,
                    madeOf: product.MadeOf,
                    originCountry: product.OriginCountry,
                    size: product.Size,
                    amountInStock: product.AmountInStock,
                    price: product.Price,
                    tags: product.Tags,
                    images: product.Images,
                    salesCount: product.SalesCount,
                    releaseDate: product.ReleaseDate,
                    discount: product.discount
                );

                ConditionLbl.Visible = true;
                ConditionLbl.Content = $"Condition - {conditions[currentConditionIndex]}";
                CollectionNameTxtBox.Visible = false;
                CollectionBorder.Visible = false;
            }
            else if (!IsVintageCheckBox.Checked && product is VintageProduct)
            {
                product = new DefaultProduct(
                    collectionName: CollectionNameTxtBox.Text,
                    id: product.Id,
                    name: product.Name,
                    brand: product.Brand,
                    description: product.Description,
                    madeOf: product.MadeOf,
                    originCountry: product.OriginCountry,
                    size: product.Size,
                    amountInStock: product.AmountInStock,
                    price: product.Price,
                    tags: product.Tags,
                    images: product.Images,
                    salesCount: product.SalesCount,
                    releaseDate: product.ReleaseDate,
                    discount: product.discount
                );

                ConditionLbl.Visible = false;
                CollectionNameTxtBox.Visible = true;
                CollectionBorder.Visible = true;
            }
        }


        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            if (isLoadingData) return;
            ApproveChangesBtn.Visible = true;
        }

        private void OriginTxtBox_TextChanged(object sender, EventArgs e)
        {
            if (isLoadingData) return;
            ApproveChangesBtn.Visible = true;
            OriginCountryLbl.Content = $"From {OriginTxtBox.Text}";
        }

        private void LoadProductData()
        {
            isLoadingData = true;
            NameTxtBox.Text = product.Name;
            DescriptionTxtBox.Text = product.Description;
            BrandTxtBox.Text = product.Brand;
            MadeOfTxtBox.Text = product.MadeOf;
            OriginTxtBox.Text = product.OriginCountry;
            OriginCountryLbl.Content = $"From {product.OriginCountry}";
            SizeLbl.Content = $"Size - {sizes[currentSizeIndex]}";
            PriceNumeric.Value = product.Price;
            ReleaseDatePicker.Value = product.ReleaseDate?.ToDateTime(new TimeOnly(0, 0)) ?? DateTime.Now;
            StockNumeric.Value = product.AmountInStock;

            LoadTags(product.Tags);


            if (product is DefaultProduct newProduct)
            {
                ConditionLbl.Visible = false;
                CollectionNameLbl.Visible = true;
                CollectionNameLbl.Content = $"Collection - {newProduct.CollectionName}";
                CollectionNameTxtBox.Visible = true;
                CollectionNameTxtBox.Text = newProduct.CollectionName;
                CollectionBorder.Visible = true;
                IsVintageCheckBox.Checked = false;
            }
            else if (product is VintageProduct vintageProduct)
            {
                ConditionLbl.Visible = true;
                ConditionLbl.Content = $"Condition - {conditions[currentConditionIndex]}";
                IsVintageCheckBox.Checked = true;
                CollectionNameTxtBox.Visible = false;
                CollectionBorder.Visible = false;
            }
            else
            {
                ConditionLbl.Visible = false;
                CollectionNameLbl.Visible = false;
                CollectionNameTxtBox.Visible = false;
                CollectionBorder.Visible = false;
            }

            if (product.Images != null && product.Images.Count > 0)
            {
                LoadImage(product.Images[currentImageIndex]);
            }
            isLoadingData = false;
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

            if (product is DefaultProduct)
            {
                updatedProduct = new DefaultProduct(
                    collectionName: CollectionNameTxtBox.Text,
                    id: product.Id,
                    name: NameTxtBox.Text,
                    brand: BrandTxtBox.Text,
                    description: DescriptionTxtBox.Text,
                    madeOf: MadeOfTxtBox.Text,
                    originCountry: OriginTxtBox.Text,
                    size: sizes[currentSizeIndex],
                    amountInStock: (int)StockNumeric.Value,
                    price: PriceNumeric.Value,
                    tags: product.Tags,
                    images: product.Images,
                    salesCount: product.SalesCount,
                    releaseDate: DateOnly.FromDateTime(ReleaseDatePicker.Value),
                    discount: product.discount
                );

            }
            else if (product is VintageProduct)
            {
                updatedProduct = new VintageProduct(
                    condition: conditions[currentConditionIndex],
                    id: product.Id,
                    name: NameTxtBox.Text,
                    brand: BrandTxtBox.Text,
                    description: DescriptionTxtBox.Text,
                    madeOf: MadeOfTxtBox.Text,
                    originCountry: OriginTxtBox.Text,
                    size: sizes[currentSizeIndex],
                    amountInStock: (int)StockNumeric.Value,
                    price: PriceNumeric.Value,
                    tags: product.Tags,
                    images: product.Images,
                    salesCount: product.SalesCount,
                    releaseDate: DateOnly.FromDateTime(ReleaseDatePicker.Value),
                    discount: product.discount
                );
            }
            else
            {
                MessageBox.Show("Unknown product type.");
                return;
            }

            try
            {
                if (productManager.UpdateProduct(updatedProduct) == true)
                {
                    product = updatedProduct;
                    tagsChanged = false;
                    MessageBox.Show("Product changes have been approved and saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ApproveChangesBtn.Visible = false;

                }
                else
                {
                    MessageBox.Show("Product was not saved");
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving changes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GoBackBtn_Click(object sender, EventArgs e)
        {
            GoBackToProducts?.Invoke();
        }

        private void DeleteProductBtn_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    productManager.DeleteProduct(product);
                    MessageBox.Show("Product has been successfully deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    GoBackToProducts?.Invoke();
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while deleting the product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SizeLbl_Click(object sender, EventArgs e)
        {
            currentSizeIndex = (currentSizeIndex + 1) % sizes.Count;
            SizeLbl.Content = $"Size - {sizes[currentSizeIndex]}";

            ApproveChangesBtn.Visible = true;
        }

        private void ConditionLbl_Click(object sender, EventArgs e)
        {
            if (product is VintageProduct)
            {
                currentConditionIndex = (currentConditionIndex + 1) % conditions.Count;
                ConditionLbl.Content = $"Condition - {conditions[currentConditionIndex]}";

                ApproveChangesBtn.Visible = true;
            }
        }

        private void ProductInfoForm_Load(object sender, EventArgs e)
        {
            LoadProductData();
        }

        private void PriceNumeric_ValueChanged(object sender, EventArgs e)
        {

        }

        private void StockNumeric_ValueChanged(object sender, EventArgs e)
        {
            if (isLoadingData) return;
            ApproveChangesBtn.Visible = true;
        }


        private void CollectionNameLbl_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(CollectionNameTxtBox.Text))
            {
                MessageBox.Show(CollectionNameTxtBox.Text);
            }
        }

        private void OriginCountryLbl_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(OriginCountryLbl.Text))
            {
                MessageBox.Show(OriginCountryLbl.Text);
            }
        }

        private void PriceNumeric_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Price with discount - {product.GetPriceWithDiscount()}");
        }

        private void DeleteImageBtn_Click(object sender, EventArgs e)
        {
            if (product.Images == null || product.Images.Count == 0)
            {
                MessageBox.Show("No images to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to delete the current image?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    string imageUrl = product.Images[currentImageIndex];
                    int imageId = productManager.GetImageIdByUrl(imageUrl);
                    productManager.DeleteProductImage(imageId);

                    product.Images.RemoveAt(currentImageIndex);

                    if (product.Images.Count > 0)
                    {
                        currentImageIndex = currentImageIndex % product.Images.Count;
                        LoadImage(product.Images[currentImageIndex]);
                    }
                    else
                    {
                        product.Images.Add("https://blocks.astratic.com/img/general-img-landscape.png");
                        currentImageIndex = 0;
                        LoadImage(product.Images[currentImageIndex]);
                        MessageBox.Show("All images are deleted. Only the standart one will be left.");
                    }


                    MessageBox.Show("Image deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while deleting the image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void TagsLbl_Click(object sender, EventArgs e)
        {
            ProductManageTags productManageTags = new ProductManageTags(tagManager, product.Tags);
            productManageTags.ShowDialog();

            if (product.Tags != productManageTags.assignedTags)
            {
                product.Tags = productManageTags.assignedTags;
                tagsChanged = true;
                LoadTags(product.Tags);
            }
        }


        private void LoadTags(List<Tag> productTags)
        {
            TagsLbl.Content = "Tags: " + string.Join(", ", productTags.Select(tag => tag.Name)) + " (Click to edit)";
            if (tagsChanged)
            {
                ApproveChangesBtn.Visible = true; 
            }
        }

        private void AddImageBtn_Click(object sender, EventArgs e)
        {
            try
            {
                ProductImageAdd productImageAdd = new ProductImageAdd();
                productImageAdd.ShowDialog();

                if (!string.IsNullOrWhiteSpace(productImageAdd.imageLink))
                {
                    string link = productImageAdd.imageLink;
                    product.Images.Add(link);
                    productManager.AddProductImage(product.Id, link);
                    currentImageIndex = product.Images.Count - 1;
                    MessageBox.Show($"Image link added: {link}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadImage(link);
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
