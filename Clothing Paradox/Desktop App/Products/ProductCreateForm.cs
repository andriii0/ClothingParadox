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
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;
using BLLClassLibrary.Strategies;
using DAL;
using DALClassLibrary;
using Desktop_App.Tags;
using Size = BLLClassLibrary.Enums.Size;


namespace Desktop_App.Products
{
    public partial class ProductCreateForm : Form
    {
        private ProductManager productManager;
        private TagManager tagManager;
        private DiscountManager discountManager;

        private List<Size> sizes;
        private List<Condition> conditions;
        private List<string> imageLinks = new List<string>();
        private List<Tag> productTags = new List<Tag>();

        private int currentImageIndex = 0;
        private int currentSizeIndex = 0;
        private int currentConditionIndex = 0;

        public event Action GoBackToProducts;

        public ProductCreateForm(ProductManager productManager, TagManager tagManager, DiscountManager discountManager)
        {
            InitializeComponent();
            this.productManager = productManager;
            this.tagManager = tagManager;
            this.discountManager = discountManager;

            sizes = Enum.GetValues(typeof(Size)).Cast<Size>().ToList();
            conditions = Enum.GetValues(typeof(Condition)).Cast<Condition>().ToList();

            ApproveBtn.Visible = false;
            SetupEventHandlers();

            InitializeForm();

            ConditionLbl.BringToFront();
            CollectionNameLbl.SendToBack();
        }

        private void SetupEventHandlers()
        {
            NameTxtBox.TextChanged += TextBox_TextChanged;
            DescriptionTxtBox.TextChanged += TextBox_TextChanged;
            BrandTxtBox.TextChanged += TextBox_TextChanged;
            MadeOfTxtBox.TextChanged += TextBox_TextChanged;
            ReleaseDatePicker.ValueChanged += TextBox_TextChanged;
            PriceNumeric.ValueChanged += TextBox_TextChanged;
            CollectionNameTxtBox.TextChanged += CollectionNameTxtBox_TextChanged;
            OriginTxtBox.TextChanged += OriginTxtBox_TextChanged;
            IsVintageCheckBox.CheckedChanged += IsVintageCheckBox_CheckedChanged;
            StockNumeric.ValueChanged += TextBox_TextChanged;

            SizeLbl.Click += SizeLbl_Click;
            ConditionLbl.Click += ConditionLbl_Click;

            ApproveBtn.Visible = false;
        }

        private void CollectionNameTxtBox_TextChanged(object sender, EventArgs e)
        {
            CollectionNameLbl.Content = $"Collection Name: {CollectionNameTxtBox.Text}";
            ApproveBtn.Visible = true;
        }

        private void OriginTxtBox_TextChanged(object sender, EventArgs e)
        {
            OriginCountryLbl.Content = $"Origin Country: {OriginTxtBox.Text}";
            ApproveBtn.Visible = true;
        }

        private void InitializeForm()
        {
            NameTxtBox.Text = string.Empty;
            DescriptionTxtBox.Text = string.Empty;
            BrandTxtBox.Text = string.Empty;
            MadeOfTxtBox.Text = string.Empty;
            OriginTxtBox.Text = string.Empty;
            CollectionNameTxtBox.Text = string.Empty;

            ReleaseDatePicker.Value = DateTime.Now;
            PriceNumeric.Value = 0;
            StockNumeric.Value = 0;

            currentSizeIndex = 0;
            SizeLbl.Content = $"Size - {sizes[currentSizeIndex]}";

            currentConditionIndex = 0;
            ConditionLbl.Content = $"Condition - {conditions[currentConditionIndex]}";

            CollectionNameTxtBox.Visible = true;
            CollectionBorder.Visible = true;
            ConditionLbl.Visible = false;
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            ApproveBtn.Visible = true;
        }

        private void IsVintageCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (IsVintageCheckBox.Checked)
            {
                ConditionLbl.Visible = true;
                CollectionNameTxtBox.Visible = false;
                CollectionBorder.Visible = false;
            }
            else
            {
                ConditionLbl.Visible = false;
                CollectionNameTxtBox.Visible = true;
                CollectionBorder.Visible = true;
            }

            ApproveBtn.Visible = true;
        }

        private void SizeLbl_Click(object sender, EventArgs e)
        {
            currentSizeIndex = (currentSizeIndex + 1) % sizes.Count;
            SizeLbl.Content = $"Size - {sizes[currentSizeIndex]}";

            ApproveBtn.Visible = true;
        }

        private void ConditionLbl_Click(object sender, EventArgs e)
        {
            if (IsVintageCheckBox.Checked)
            {
                currentConditionIndex = (currentConditionIndex + 1) % conditions.Count;
                ConditionLbl.Content = $"Condition - {conditions[currentConditionIndex]}";

                ApproveBtn.Visible = true;
            }
        }

        private void ApproveChangesBtn_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Product newProduct;

            if (IsVintageCheckBox.Checked)
            {
                newProduct = new VintageProduct(
                    condition: conditions[currentConditionIndex],
                    id: 0,
                    name: NameTxtBox.Text,
                    brand: BrandTxtBox.Text,
                    description: DescriptionTxtBox.Text,
                    madeOf: MadeOfTxtBox.Text,
                    originCountry: OriginTxtBox.Text,
                    size: sizes[currentSizeIndex],
                    amountInStock: (int)StockNumeric.Value,
                    price: PriceNumeric.Value,
                    tags: productTags,
                    images: imageLinks,
                    salesCount: 0,
                    releaseDate: DateOnly.FromDateTime(ReleaseDatePicker.Value),
                    discount: null
                );
            }
            else
            {
                newProduct = new DefaultProduct(
                    collectionName: CollectionNameTxtBox.Text,
                    id: 0,
                    name: NameTxtBox.Text,
                    brand: BrandTxtBox.Text,
                    description: DescriptionTxtBox.Text,
                    madeOf: MadeOfTxtBox.Text,
                    originCountry: OriginTxtBox.Text,
                    size: sizes[currentSizeIndex],
                    amountInStock: (int)StockNumeric.Value,
                    price: PriceNumeric.Value,
                    tags: productTags,
                    images: imageLinks,
                    salesCount: 0,
                    releaseDate: DateOnly.FromDateTime(ReleaseDatePicker.Value),
                    discount: null
                );
            }
            decimal recommendedPrice = newProduct.GetRecommendedPrice();

            DialogResult result = MessageBox.Show(
                $"The recommended price for this product is {recommendedPrice:F2} $. Do you want to use this price?",
                "Recommended Price",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                newProduct.Price = recommendedPrice;
            }

            try
            {
                if (productManager.AddProduct(newProduct))
                {
                    MessageBox.Show("New product has been successfully created.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    GoBackToProducts?.Invoke();
                }
                else
                {
                    MessageBox.Show("Failed to create the product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while creating the product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(NameTxtBox.Text) ||
                string.IsNullOrWhiteSpace(DescriptionTxtBox.Text) ||
                string.IsNullOrWhiteSpace(BrandTxtBox.Text) ||
                string.IsNullOrWhiteSpace(MadeOfTxtBox.Text) ||
                string.IsNullOrWhiteSpace(OriginTxtBox.Text))
            {
                return false;
            }

            if (!IsVintageCheckBox.Checked && string.IsNullOrWhiteSpace(CollectionNameTxtBox.Text))
            {
                return false;
            }

            return true;
        }


        private void GoBackBtn_Click(object sender, EventArgs e)
        {
            GoBackToProducts?.Invoke();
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

        private void DeleteImageBtn_Click(object sender, EventArgs e)
        {
            if (imageLinks == null || imageLinks.Count == 0)
            {
                MessageBox.Show("No images to delete.");
                return;
            }

            imageLinks.RemoveAt(currentImageIndex);

            if (imageLinks.Count > 0)
            {
                currentImageIndex = (currentImageIndex == 0) ? 0 : currentImageIndex - 1;
                UpdatePictureBox(); 
            }
            else
            {
                pictureBox.Image = null;
                MessageBox.Show("No images left.");
            }
        }



        private void AddImageBtn_Click(object sender, EventArgs e)
        {
            ProductImageAdd productImageAdd = new ProductImageAdd();
            productImageAdd.ShowDialog();

            if (!string.IsNullOrWhiteSpace(productImageAdd.imageLink))
            {
                imageLinks.Add(productImageAdd.imageLink);
                currentImageIndex = imageLinks.Count - 1;
                MessageBox.Show($"Image link added: {productImageAdd.imageLink}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UpdatePictureBox(); 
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
            if (imageLinks == null || imageLinks.Count == 0) return;

            currentImageIndex = (currentImageIndex - 1 + imageLinks.Count) % imageLinks.Count;
            LoadImage(imageLinks[currentImageIndex]);
        }

        private void NextImg_Click(object sender, EventArgs e)
        {
            if (imageLinks == null || imageLinks.Count == 0) return;

            currentImageIndex = (currentImageIndex + 1) % imageLinks.Count;
            LoadImage(imageLinks[currentImageIndex]);
        }

        private void UpdatePictureBox()
        {
            if (imageLinks != null && imageLinks.Count > 0)
            {
                LoadImage(imageLinks[currentImageIndex]);
            }
            else
            {
                pictureBox.Image = null; 
            }
        }


        private void TagsLbl_Click(object sender, EventArgs e)
        {
            ProductManageTags productManageTags = new ProductManageTags(tagManager, productTags);
            productManageTags.ShowDialog();
            productTags = productManageTags.assignedTags;
            UpdateTags();
        }

        private void UpdateTags()
        {
            TagsLbl.Content = "Tags: " + string.Join(", ", productTags.Select(tag => tag.Name)) + " (Click to edit)";
        }
    }
}