namespace Desktop_App.Products
{
    partial class ProductInfoForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TopBarPanel = new CuoreUI.Controls.cuiBorder();
            BtnClose = new Button();
            MinimizeBtn = new Button();
            BtnMaximize = new Button();
            DeleteProductBtn = new CuoreUI.Controls.cuiPictureBox();
            GoBackBtn = new CuoreUI.Controls.cuiPictureBox();
            ApproveChangesBtn = new CuoreUI.Controls.cuiButton();
            cuiBorder9 = new CuoreUI.Controls.cuiBorder();
            cuiBorder5 = new CuoreUI.Controls.cuiBorder();
            NameTxtBox = new TextBox();
            cuiBorder4 = new CuoreUI.Controls.cuiBorder();
            OriginCountryLbl = new CuoreUI.Controls.cuiLabel();
            cuiBorder2 = new CuoreUI.Controls.cuiBorder();
            CollectionNameLbl = new CuoreUI.Controls.cuiLabel();
            ConditionLbl = new CuoreUI.Controls.cuiLabel();
            cuiBorder10 = new CuoreUI.Controls.cuiBorder();
            SizeLbl = new CuoreUI.Controls.cuiLabel();
            cuiSeparator1 = new CuoreUI.Controls.cuiSeparator();
            cuiBorder1 = new CuoreUI.Controls.cuiBorder();
            cuiLabel1 = new CuoreUI.Controls.cuiLabel();
            PriceNumeric = new NumericUpDown();
            Panel = new CuoreUI.Controls.cuiBorder();
            cuiBorder14 = new CuoreUI.Controls.cuiBorder();
            DeleteImageBtn = new CuoreUI.Controls.cuiPictureBox();
            NextImg = new CuoreUI.Controls.cuiButton();
            PrevImg = new CuoreUI.Controls.cuiButton();
            pictureBox = new PictureBox();
            cuiBorder6 = new CuoreUI.Controls.cuiBorder();
            BrandTxtBox = new TextBox();
            cuiBorder7 = new CuoreUI.Controls.cuiBorder();
            MadeOfTxtBox = new TextBox();
            cuiBorder3 = new CuoreUI.Controls.cuiBorder();
            TagsLbl = new CuoreUI.Controls.cuiLabel();
            ReleaseDatePicker = new DateTimePicker();
            releaseBorder = new CuoreUI.Controls.cuiBorder();
            cuiBorder8 = new CuoreUI.Controls.cuiBorder();
            OriginTxtBox = new TextBox();
            cuiBorder12 = new CuoreUI.Controls.cuiBorder();
            DescriptionTxtBox = new RichTextBox();
            IsVintageCheckBox = new CheckBox();
            CollectionNameTxtBox = new TextBox();
            CollectionBorder = new CuoreUI.Controls.cuiBorder();
            cuiBorder13 = new CuoreUI.Controls.cuiBorder();
            StockNumeric = new NumericUpDown();
            cuiLabel2 = new CuoreUI.Controls.cuiLabel();
            cuiBorder11 = new CuoreUI.Controls.cuiBorder();
            AddImageBtn = new CuoreUI.Controls.cuiPictureBox();
            TopBarPanel.SuspendLayout();
            cuiBorder9.SuspendLayout();
            cuiBorder5.SuspendLayout();
            cuiBorder4.SuspendLayout();
            cuiBorder2.SuspendLayout();
            cuiBorder10.SuspendLayout();
            cuiBorder1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PriceNumeric).BeginInit();
            Panel.SuspendLayout();
            cuiBorder14.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            cuiBorder6.SuspendLayout();
            cuiBorder7.SuspendLayout();
            cuiBorder3.SuspendLayout();
            releaseBorder.SuspendLayout();
            cuiBorder8.SuspendLayout();
            cuiBorder12.SuspendLayout();
            CollectionBorder.SuspendLayout();
            cuiBorder13.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)StockNumeric).BeginInit();
            cuiBorder11.SuspendLayout();
            SuspendLayout();
            // 
            // TopBarPanel
            // 
            TopBarPanel.BackColor = Color.FromArgb(41, 41, 41);
            TopBarPanel.Controls.Add(BtnClose);
            TopBarPanel.Controls.Add(MinimizeBtn);
            TopBarPanel.Controls.Add(BtnMaximize);
            TopBarPanel.Dock = DockStyle.Top;
            TopBarPanel.Location = new Point(0, 0);
            TopBarPanel.Name = "TopBarPanel";
            TopBarPanel.OutlineThickness = 1F;
            TopBarPanel.PanelColor = Color.FromArgb(228, 228, 228);
            TopBarPanel.PanelOutlineColor = Color.FromArgb(228, 228, 228);
            TopBarPanel.Rounding = new Padding(0, 15, 0, 0);
            TopBarPanel.Size = new Size(909, 45);
            TopBarPanel.TabIndex = 3;
            // 
            // BtnClose
            // 
            BtnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BtnClose.BackColor = Color.Transparent;
            BtnClose.FlatAppearance.BorderSize = 0;
            BtnClose.FlatStyle = FlatStyle.Flat;
            BtnClose.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            BtnClose.ForeColor = Color.Black;
            BtnClose.Location = new Point(1428, 4);
            BtnClose.Margin = new Padding(3, 4, 3, 4);
            BtnClose.Name = "BtnClose";
            BtnClose.Size = new Size(42, 33);
            BtnClose.TabIndex = 2;
            BtnClose.Text = "X";
            BtnClose.UseVisualStyleBackColor = false;
            // 
            // MinimizeBtn
            // 
            MinimizeBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            MinimizeBtn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            MinimizeBtn.BackColor = Color.Transparent;
            MinimizeBtn.FlatAppearance.BorderSize = 0;
            MinimizeBtn.FlatStyle = FlatStyle.Flat;
            MinimizeBtn.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            MinimizeBtn.ForeColor = Color.Black;
            MinimizeBtn.Location = new Point(1332, 4);
            MinimizeBtn.Margin = new Padding(3, 4, 3, 4);
            MinimizeBtn.Name = "MinimizeBtn";
            MinimizeBtn.Size = new Size(42, 33);
            MinimizeBtn.TabIndex = 0;
            MinimizeBtn.Text = "_";
            MinimizeBtn.UseVisualStyleBackColor = false;
            // 
            // BtnMaximize
            // 
            BtnMaximize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnMaximize.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BtnMaximize.BackColor = Color.Transparent;
            BtnMaximize.FlatAppearance.BorderSize = 0;
            BtnMaximize.FlatStyle = FlatStyle.Flat;
            BtnMaximize.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            BtnMaximize.ForeColor = Color.Black;
            BtnMaximize.Location = new Point(1380, 4);
            BtnMaximize.Margin = new Padding(3, 4, 3, 4);
            BtnMaximize.Name = "BtnMaximize";
            BtnMaximize.Size = new Size(42, 33);
            BtnMaximize.TabIndex = 1;
            BtnMaximize.Text = "🗖";
            BtnMaximize.UseVisualStyleBackColor = false;
            // 
            // DeleteProductBtn
            // 
            DeleteProductBtn.BackColor = Color.Transparent;
            DeleteProductBtn.BackgroundImage = Properties.Resources.icons8_мусор_50;
            DeleteProductBtn.BackgroundImageLayout = ImageLayout.Center;
            DeleteProductBtn.Content = null;
            DeleteProductBtn.CornerRadius = 8;
            DeleteProductBtn.ImageTint = Color.White;
            DeleteProductBtn.Location = new Point(4, 3);
            DeleteProductBtn.Margin = new Padding(4, 3, 4, 3);
            DeleteProductBtn.Name = "DeleteProductBtn";
            DeleteProductBtn.Size = new Size(57, 59);
            DeleteProductBtn.TabIndex = 0;
            DeleteProductBtn.Click += DeleteProductBtn_Click;
            // 
            // GoBackBtn
            // 
            GoBackBtn.BackColor = Color.Transparent;
            GoBackBtn.Content = Properties.Resources.icons8_стрелка_назад_50__1_;
            GoBackBtn.CornerRadius = 8;
            GoBackBtn.ImageTint = Color.White;
            GoBackBtn.Location = new Point(13, 51);
            GoBackBtn.Margin = new Padding(4, 3, 4, 3);
            GoBackBtn.Name = "GoBackBtn";
            GoBackBtn.Size = new Size(46, 39);
            GoBackBtn.TabIndex = 28;
            GoBackBtn.Click += GoBackBtn_Click;
            // 
            // ApproveChangesBtn
            // 
            ApproveChangesBtn.CheckButton = false;
            ApproveChangesBtn.Checked = false;
            ApproveChangesBtn.CheckedBackground = Color.FromArgb(52, 153, 106);
            ApproveChangesBtn.CheckedImageTint = Color.White;
            ApproveChangesBtn.CheckedOutline = Color.FromArgb(52, 153, 106);
            ApproveChangesBtn.Content = "Approve changes";
            ApproveChangesBtn.DialogResult = DialogResult.None;
            ApproveChangesBtn.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold);
            ApproveChangesBtn.ForeColor = Color.White;
            ApproveChangesBtn.HoverBackground = Color.FromArgb(82, 183, 136);
            ApproveChangesBtn.HoveredImageTint = Color.White;
            ApproveChangesBtn.HoverOutline = Color.Empty;
            ApproveChangesBtn.Image = Properties.Resources.icons8_checked_501;
            ApproveChangesBtn.ImageAutoCenter = true;
            ApproveChangesBtn.ImageExpand = new Point(0, 0);
            ApproveChangesBtn.ImageOffset = new Point(0, 0);
            ApproveChangesBtn.ImageTint = Color.White;
            ApproveChangesBtn.Location = new Point(465, 543);
            ApproveChangesBtn.Name = "ApproveChangesBtn";
            ApproveChangesBtn.NormalBackground = Color.FromArgb(82, 183, 136);
            ApproveChangesBtn.NormalOutline = Color.Empty;
            ApproveChangesBtn.OutlineThickness = 1.6F;
            ApproveChangesBtn.PressedBackground = Color.FromArgb(52, 153, 106);
            ApproveChangesBtn.PressedImageTint = Color.White;
            ApproveChangesBtn.PressedOutline = Color.Empty;
            ApproveChangesBtn.Rounding = new Padding(8);
            ApproveChangesBtn.Size = new Size(432, 47);
            ApproveChangesBtn.TabIndex = 27;
            ApproveChangesBtn.TextOffset = new Point(0, 0);
            ApproveChangesBtn.Click += ApproveChangesBtn_Click;
            // 
            // cuiBorder9
            // 
            cuiBorder9.Controls.Add(DeleteProductBtn);
            cuiBorder9.Location = new Point(831, 51);
            cuiBorder9.Name = "cuiBorder9";
            cuiBorder9.OutlineThickness = 1F;
            cuiBorder9.PanelColor = Color.FromArgb(235, 87, 87);
            cuiBorder9.PanelOutlineColor = Color.FromArgb(235, 87, 87);
            cuiBorder9.Rounding = new Padding(15);
            cuiBorder9.Size = new Size(65, 62);
            cuiBorder9.TabIndex = 29;
            // 
            // cuiBorder5
            // 
            cuiBorder5.Controls.Add(NameTxtBox);
            cuiBorder5.ForeColor = Color.FromArgb(60, 60, 60);
            cuiBorder5.Location = new Point(13, 392);
            cuiBorder5.Name = "cuiBorder5";
            cuiBorder5.OutlineThickness = 1F;
            cuiBorder5.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder5.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder5.Rounding = new Padding(15);
            cuiBorder5.Size = new Size(434, 43);
            cuiBorder5.TabIndex = 19;
            // 
            // NameTxtBox
            // 
            NameTxtBox.BackColor = Color.FromArgb(247, 247, 247);
            NameTxtBox.BorderStyle = BorderStyle.None;
            NameTxtBox.Font = new Font("Segoe UI", 18F);
            NameTxtBox.ForeColor = Color.Black;
            NameTxtBox.Location = new Point(3, 8);
            NameTxtBox.Name = "NameTxtBox";
            NameTxtBox.PlaceholderText = "Name";
            NameTxtBox.Size = new Size(415, 32);
            NameTxtBox.TabIndex = 1;
            // 
            // cuiBorder4
            // 
            cuiBorder4.Controls.Add(OriginCountryLbl);
            cuiBorder4.Location = new Point(637, 607);
            cuiBorder4.Name = "cuiBorder4";
            cuiBorder4.OutlineThickness = 1F;
            cuiBorder4.PanelColor = Color.FromArgb(87, 140, 235);
            cuiBorder4.PanelOutlineColor = Color.FromArgb(87, 140, 235);
            cuiBorder4.Rounding = new Padding(15);
            cuiBorder4.Size = new Size(255, 57);
            cuiBorder4.TabIndex = 18;
            // 
            // OriginCountryLbl
            // 
            OriginCountryLbl.BackColor = Color.Transparent;
            OriginCountryLbl.Content = "From\\ USA";
            OriginCountryLbl.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            OriginCountryLbl.ForeColor = Color.White;
            OriginCountryLbl.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            OriginCountryLbl.Location = new Point(15, 12);
            OriginCountryLbl.Margin = new Padding(4, 3, 4, 3);
            OriginCountryLbl.Name = "OriginCountryLbl";
            OriginCountryLbl.Size = new Size(236, 36);
            OriginCountryLbl.TabIndex = 31;
            OriginCountryLbl.Click += OriginCountryLbl_Click;
            // 
            // cuiBorder2
            // 
            cuiBorder2.Controls.Add(CollectionNameLbl);
            cuiBorder2.Controls.Add(ConditionLbl);
            cuiBorder2.Location = new Point(325, 607);
            cuiBorder2.Name = "cuiBorder2";
            cuiBorder2.OutlineThickness = 1F;
            cuiBorder2.PanelColor = Color.FromArgb(87, 188, 144);
            cuiBorder2.PanelOutlineColor = Color.FromArgb(87, 188, 144);
            cuiBorder2.Rounding = new Padding(15);
            cuiBorder2.Size = new Size(255, 57);
            cuiBorder2.TabIndex = 16;
            // 
            // CollectionNameLbl
            // 
            CollectionNameLbl.BackColor = Color.Transparent;
            CollectionNameLbl.Content = "Сollection\\ name";
            CollectionNameLbl.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CollectionNameLbl.ForeColor = Color.White;
            CollectionNameLbl.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            CollectionNameLbl.Location = new Point(4, 12);
            CollectionNameLbl.Margin = new Padding(4, 3, 4, 3);
            CollectionNameLbl.Name = "CollectionNameLbl";
            CollectionNameLbl.Size = new Size(247, 45);
            CollectionNameLbl.TabIndex = 31;
            CollectionNameLbl.Click += CollectionNameLbl_Click;
            // 
            // ConditionLbl
            // 
            ConditionLbl.BackColor = Color.Transparent;
            ConditionLbl.Content = "Condition";
            ConditionLbl.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ConditionLbl.ForeColor = Color.White;
            ConditionLbl.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            ConditionLbl.Location = new Point(4, 12);
            ConditionLbl.Margin = new Padding(4, 3, 4, 3);
            ConditionLbl.Name = "ConditionLbl";
            ConditionLbl.Size = new Size(221, 36);
            ConditionLbl.TabIndex = 33;
            ConditionLbl.Click += ConditionLbl_Click;
            // 
            // cuiBorder10
            // 
            cuiBorder10.Controls.Add(SizeLbl);
            cuiBorder10.Location = new Point(21, 607);
            cuiBorder10.Name = "cuiBorder10";
            cuiBorder10.OutlineThickness = 1F;
            cuiBorder10.PanelColor = Color.FromArgb(235, 87, 87);
            cuiBorder10.PanelOutlineColor = Color.FromArgb(235, 87, 87);
            cuiBorder10.Rounding = new Padding(15);
            cuiBorder10.Size = new Size(255, 57);
            cuiBorder10.TabIndex = 15;
            // 
            // SizeLbl
            // 
            SizeLbl.BackColor = Color.Transparent;
            SizeLbl.Content = "Size";
            SizeLbl.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            SizeLbl.ForeColor = Color.White;
            SizeLbl.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            SizeLbl.Location = new Point(15, 12);
            SizeLbl.Margin = new Padding(4, 3, 4, 3);
            SizeLbl.Name = "SizeLbl";
            SizeLbl.Size = new Size(221, 36);
            SizeLbl.TabIndex = 29;
            SizeLbl.Click += SizeLbl_Click;
            // 
            // cuiSeparator1
            // 
            cuiSeparator1.ForeColor = Color.FromArgb(34, 34, 34);
            cuiSeparator1.Location = new Point(-9, 570);
            cuiSeparator1.Margin = new Padding(4, 3, 4, 3);
            cuiSeparator1.Name = "cuiSeparator1";
            cuiSeparator1.SeparatorMargin = 8;
            cuiSeparator1.Size = new Size(928, 47);
            cuiSeparator1.TabIndex = 13;
            cuiSeparator1.Thickness = 1F;
            cuiSeparator1.Vertical = false;
            // 
            // cuiBorder1
            // 
            cuiBorder1.Controls.Add(cuiLabel1);
            cuiBorder1.Controls.Add(PriceNumeric);
            cuiBorder1.ForeColor = Color.FromArgb(60, 60, 60);
            cuiBorder1.Location = new Point(236, 546);
            cuiBorder1.Name = "cuiBorder1";
            cuiBorder1.OutlineThickness = 1F;
            cuiBorder1.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder1.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder1.Rounding = new Padding(15);
            cuiBorder1.Size = new Size(217, 44);
            cuiBorder1.TabIndex = 20;
            // 
            // cuiLabel1
            // 
            cuiLabel1.BackColor = Color.Transparent;
            cuiLabel1.Content = "\\$";
            cuiLabel1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            cuiLabel1.ForeColor = Color.FromArgb(60, 60, 60);
            cuiLabel1.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            cuiLabel1.Location = new Point(177, 3);
            cuiLabel1.Margin = new Padding(4, 3, 4, 3);
            cuiLabel1.Name = "cuiLabel1";
            cuiLabel1.Size = new Size(34, 35);
            cuiLabel1.TabIndex = 38;
            // 
            // PriceNumeric
            // 
            PriceNumeric.BackColor = Color.FromArgb(247, 247, 247);
            PriceNumeric.BorderStyle = BorderStyle.None;
            PriceNumeric.DecimalPlaces = 2;
            PriceNumeric.Font = new Font("Segoe UI", 18F);
            PriceNumeric.ForeColor = Color.FromArgb(60, 60, 60);
            PriceNumeric.Location = new Point(3, 3);
            PriceNumeric.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            PriceNumeric.Name = "PriceNumeric";
            PriceNumeric.Size = new Size(167, 35);
            PriceNumeric.TabIndex = 0;
            PriceNumeric.ValueChanged += PriceNumeric_ValueChanged;
            PriceNumeric.Click += PriceNumeric_Click;
            // 
            // Panel
            // 
            Panel.Controls.Add(cuiBorder11);
            Panel.Controls.Add(cuiBorder14);
            Panel.Controls.Add(NextImg);
            Panel.Controls.Add(PrevImg);
            Panel.Controls.Add(pictureBox);
            Panel.Location = new Point(13, 96);
            Panel.Name = "Panel";
            Panel.OutlineThickness = 1F;
            Panel.PanelColor = Color.FromArgb(247, 247, 247);
            Panel.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            Panel.Rounding = new Padding(20);
            Panel.Size = new Size(434, 281);
            Panel.TabIndex = 30;
            // 
            // cuiBorder14
            // 
            cuiBorder14.Controls.Add(DeleteImageBtn);
            cuiBorder14.Location = new Point(371, 224);
            cuiBorder14.Name = "cuiBorder14";
            cuiBorder14.OutlineThickness = 1F;
            cuiBorder14.PanelColor = Color.FromArgb(235, 87, 87);
            cuiBorder14.PanelOutlineColor = Color.FromArgb(235, 87, 87);
            cuiBorder14.Rounding = new Padding(15);
            cuiBorder14.Size = new Size(49, 45);
            cuiBorder14.TabIndex = 30;
            // 
            // DeleteImageBtn
            // 
            DeleteImageBtn.BackColor = Color.Transparent;
            DeleteImageBtn.BackgroundImage = Properties.Resources.icons8_мусор_50;
            DeleteImageBtn.BackgroundImageLayout = ImageLayout.Zoom;
            DeleteImageBtn.Content = null;
            DeleteImageBtn.CornerRadius = 8;
            DeleteImageBtn.ImageTint = Color.White;
            DeleteImageBtn.Location = new Point(4, 3);
            DeleteImageBtn.Margin = new Padding(4, 3, 4, 3);
            DeleteImageBtn.Name = "DeleteImageBtn";
            DeleteImageBtn.Size = new Size(41, 39);
            DeleteImageBtn.TabIndex = 0;
            DeleteImageBtn.Click += DeleteImageBtn_Click;
            // 
            // NextImg
            // 
            NextImg.BackColor = Color.FromArgb(247, 247, 247);
            NextImg.CheckButton = false;
            NextImg.Checked = false;
            NextImg.CheckedBackground = Color.FromArgb(60, 60, 60);
            NextImg.CheckedImageTint = Color.FromArgb(60, 60, 60);
            NextImg.CheckedOutline = Color.FromArgb(60, 60, 60);
            NextImg.Content = ">";
            NextImg.DialogResult = DialogResult.None;
            NextImg.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            NextImg.ForeColor = Color.FromArgb(247, 247, 247);
            NextImg.HoverBackground = Color.FromArgb(247, 247, 247);
            NextImg.HoveredImageTint = Color.White;
            NextImg.HoverOutline = Color.Empty;
            NextImg.Image = null;
            NextImg.ImageAutoCenter = true;
            NextImg.ImageExpand = new Point(0, 0);
            NextImg.ImageOffset = new Point(0, 0);
            NextImg.ImageTint = Color.White;
            NextImg.Location = new Point(210, 220);
            NextImg.Name = "NextImg";
            NextImg.NormalBackground = Color.FromArgb(60, 60, 60);
            NextImg.NormalOutline = Color.Empty;
            NextImg.OutlineThickness = 1.6F;
            NextImg.PressedBackground = Color.FromArgb(41, 41, 41);
            NextImg.PressedImageTint = Color.White;
            NextImg.PressedOutline = Color.Empty;
            NextImg.Rounding = new Padding(20);
            NextImg.Size = new Size(59, 58);
            NextImg.TabIndex = 2;
            NextImg.TextOffset = new Point(0, 0);
            NextImg.Click += NextImg_Click;
            // 
            // PrevImg
            // 
            PrevImg.BackColor = Color.FromArgb(247, 247, 247);
            PrevImg.CheckButton = false;
            PrevImg.Checked = false;
            PrevImg.CheckedBackground = Color.FromArgb(228, 228, 228);
            PrevImg.CheckedImageTint = Color.FromArgb(60, 60, 60);
            PrevImg.CheckedOutline = Color.FromArgb(60, 60, 60);
            PrevImg.Content = "<";
            PrevImg.DialogResult = DialogResult.None;
            PrevImg.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            PrevImg.ForeColor = Color.FromArgb(247, 247, 247);
            PrevImg.HoverBackground = Color.FromArgb(247, 247, 247);
            PrevImg.HoveredImageTint = Color.White;
            PrevImg.HoverOutline = Color.Empty;
            PrevImg.Image = null;
            PrevImg.ImageAutoCenter = true;
            PrevImg.ImageExpand = new Point(0, 0);
            PrevImg.ImageOffset = new Point(0, 0);
            PrevImg.ImageTint = Color.White;
            PrevImg.Location = new Point(145, 220);
            PrevImg.Name = "PrevImg";
            PrevImg.NormalBackground = Color.FromArgb(60, 60, 60);
            PrevImg.NormalOutline = Color.Empty;
            PrevImg.OutlineThickness = 1.6F;
            PrevImg.PressedBackground = Color.FromArgb(41, 41, 41);
            PrevImg.PressedImageTint = Color.White;
            PrevImg.PressedOutline = Color.Empty;
            PrevImg.Rounding = new Padding(20);
            PrevImg.Size = new Size(59, 58);
            PrevImg.TabIndex = 1;
            PrevImg.TextOffset = new Point(0, 0);
            PrevImg.Click += PrevImg_Click;
            // 
            // pictureBox
            // 
            pictureBox.BackColor = Color.FromArgb(247, 247, 247);
            pictureBox.Location = new Point(8, 9);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(412, 205);
            pictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox.TabIndex = 0;
            pictureBox.TabStop = false;
            // 
            // cuiBorder6
            // 
            cuiBorder6.Controls.Add(BrandTxtBox);
            cuiBorder6.Location = new Point(13, 441);
            cuiBorder6.Name = "cuiBorder6";
            cuiBorder6.OutlineThickness = 1F;
            cuiBorder6.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder6.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder6.Rounding = new Padding(15);
            cuiBorder6.Size = new Size(434, 43);
            cuiBorder6.TabIndex = 20;
            // 
            // BrandTxtBox
            // 
            BrandTxtBox.BackColor = Color.FromArgb(247, 247, 247);
            BrandTxtBox.BorderStyle = BorderStyle.None;
            BrandTxtBox.Font = new Font("Segoe UI", 18F);
            BrandTxtBox.ForeColor = Color.FromArgb(60, 60, 60);
            BrandTxtBox.Location = new Point(3, 8);
            BrandTxtBox.Name = "BrandTxtBox";
            BrandTxtBox.PlaceholderText = "Brand";
            BrandTxtBox.Size = new Size(415, 32);
            BrandTxtBox.TabIndex = 1;
            // 
            // cuiBorder7
            // 
            cuiBorder7.Controls.Add(MadeOfTxtBox);
            cuiBorder7.Location = new Point(13, 494);
            cuiBorder7.Name = "cuiBorder7";
            cuiBorder7.OutlineThickness = 1F;
            cuiBorder7.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder7.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder7.Rounding = new Padding(15);
            cuiBorder7.Size = new Size(434, 43);
            cuiBorder7.TabIndex = 20;
            // 
            // MadeOfTxtBox
            // 
            MadeOfTxtBox.BackColor = Color.FromArgb(247, 247, 247);
            MadeOfTxtBox.BorderStyle = BorderStyle.None;
            MadeOfTxtBox.Font = new Font("Segoe UI", 18F);
            MadeOfTxtBox.ForeColor = Color.FromArgb(60, 60, 60);
            MadeOfTxtBox.Location = new Point(3, 8);
            MadeOfTxtBox.Name = "MadeOfTxtBox";
            MadeOfTxtBox.PlaceholderText = "Made of ";
            MadeOfTxtBox.Size = new Size(415, 32);
            MadeOfTxtBox.TabIndex = 1;
            // 
            // cuiBorder3
            // 
            cuiBorder3.Controls.Add(TagsLbl);
            cuiBorder3.Location = new Point(66, 50);
            cuiBorder3.Name = "cuiBorder3";
            cuiBorder3.OutlineThickness = 1F;
            cuiBorder3.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder3.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder3.Rounding = new Padding(15);
            cuiBorder3.Size = new Size(759, 43);
            cuiBorder3.TabIndex = 21;
            // 
            // TagsLbl
            // 
            TagsLbl.BackColor = Color.Transparent;
            TagsLbl.Content = "Tags\\ \\(Click\\ to\\ edit\\)";
            TagsLbl.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            TagsLbl.ForeColor = Color.FromArgb(60, 60, 60);
            TagsLbl.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            TagsLbl.Location = new Point(4, 4);
            TagsLbl.Margin = new Padding(4, 3, 4, 3);
            TagsLbl.Name = "TagsLbl";
            TagsLbl.Size = new Size(740, 36);
            TagsLbl.TabIndex = 28;
            TagsLbl.Click += TagsLbl_Click;
            // 
            // ReleaseDatePicker
            // 
            ReleaseDatePicker.CalendarForeColor = Color.FromArgb(60, 60, 60);
            ReleaseDatePicker.CalendarMonthBackground = Color.FromArgb(247, 247, 247);
            ReleaseDatePicker.CalendarTitleBackColor = Color.FromArgb(60, 60, 60);
            ReleaseDatePicker.CalendarTitleForeColor = Color.FromArgb(60, 60, 60);
            ReleaseDatePicker.Font = new Font("Segoe UI", 18F);
            ReleaseDatePicker.Location = new Point(13, 3);
            ReleaseDatePicker.Name = "ReleaseDatePicker";
            ReleaseDatePicker.Size = new Size(243, 39);
            ReleaseDatePicker.TabIndex = 13;
            // 
            // releaseBorder
            // 
            releaseBorder.Controls.Add(ReleaseDatePicker);
            releaseBorder.Location = new Point(462, 392);
            releaseBorder.Name = "releaseBorder";
            releaseBorder.OutlineThickness = 1F;
            releaseBorder.PanelColor = Color.FromArgb(247, 247, 247);
            releaseBorder.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            releaseBorder.Rounding = new Padding(15);
            releaseBorder.Size = new Size(272, 43);
            releaseBorder.TabIndex = 31;
            // 
            // cuiBorder8
            // 
            cuiBorder8.Controls.Add(OriginTxtBox);
            cuiBorder8.Location = new Point(462, 441);
            cuiBorder8.Name = "cuiBorder8";
            cuiBorder8.OutlineThickness = 1F;
            cuiBorder8.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder8.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder8.Rounding = new Padding(15);
            cuiBorder8.Size = new Size(256, 43);
            cuiBorder8.TabIndex = 21;
            // 
            // OriginTxtBox
            // 
            OriginTxtBox.BackColor = Color.FromArgb(247, 247, 247);
            OriginTxtBox.BorderStyle = BorderStyle.None;
            OriginTxtBox.Font = new Font("Segoe UI", 18F);
            OriginTxtBox.ForeColor = Color.FromArgb(60, 60, 60);
            OriginTxtBox.Location = new Point(3, 8);
            OriginTxtBox.Name = "OriginTxtBox";
            OriginTxtBox.PlaceholderText = "Origin country";
            OriginTxtBox.Size = new Size(250, 32);
            OriginTxtBox.TabIndex = 1;
            // 
            // cuiBorder12
            // 
            cuiBorder12.Controls.Add(DescriptionTxtBox);
            cuiBorder12.Location = new Point(462, 96);
            cuiBorder12.Name = "cuiBorder12";
            cuiBorder12.OutlineThickness = 1F;
            cuiBorder12.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder12.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder12.Rounding = new Padding(20);
            cuiBorder12.Size = new Size(363, 281);
            cuiBorder12.TabIndex = 32;
            // 
            // DescriptionTxtBox
            // 
            DescriptionTxtBox.BackColor = Color.FromArgb(247, 247, 247);
            DescriptionTxtBox.BorderStyle = BorderStyle.None;
            DescriptionTxtBox.Font = new Font("Segoe UI", 18F);
            DescriptionTxtBox.ForeColor = Color.FromArgb(60, 60, 60);
            DescriptionTxtBox.Location = new Point(6, 9);
            DescriptionTxtBox.Name = "DescriptionTxtBox";
            DescriptionTxtBox.Size = new Size(342, 260);
            DescriptionTxtBox.TabIndex = 0;
            DescriptionTxtBox.Text = "Description";
            // 
            // IsVintageCheckBox
            // 
            IsVintageCheckBox.AutoSize = true;
            IsVintageCheckBox.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            IsVintageCheckBox.ForeColor = Color.FromArgb(60, 60, 60);
            IsVintageCheckBox.Location = new Point(16, 549);
            IsVintageCheckBox.Name = "IsVintageCheckBox";
            IsVintageCheckBox.Size = new Size(157, 36);
            IsVintageCheckBox.TabIndex = 35;
            IsVintageCheckBox.Text = "Is vintage?";
            IsVintageCheckBox.UseVisualStyleBackColor = true;
            // 
            // CollectionNameTxtBox
            // 
            CollectionNameTxtBox.BackColor = Color.FromArgb(247, 247, 247);
            CollectionNameTxtBox.BorderStyle = BorderStyle.None;
            CollectionNameTxtBox.Font = new Font("Segoe UI", 18F);
            CollectionNameTxtBox.ForeColor = Color.FromArgb(60, 60, 60);
            CollectionNameTxtBox.Location = new Point(3, 8);
            CollectionNameTxtBox.Name = "CollectionNameTxtBox";
            CollectionNameTxtBox.PlaceholderText = "Collection name";
            CollectionNameTxtBox.Size = new Size(253, 32);
            CollectionNameTxtBox.TabIndex = 1;
            // 
            // CollectionBorder
            // 
            CollectionBorder.Controls.Add(CollectionNameTxtBox);
            CollectionBorder.Location = new Point(462, 494);
            CollectionBorder.Name = "CollectionBorder";
            CollectionBorder.OutlineThickness = 1F;
            CollectionBorder.PanelColor = Color.FromArgb(247, 247, 247);
            CollectionBorder.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            CollectionBorder.Rounding = new Padding(15);
            CollectionBorder.Size = new Size(259, 43);
            CollectionBorder.TabIndex = 36;
            // 
            // cuiBorder13
            // 
            cuiBorder13.Controls.Add(StockNumeric);
            cuiBorder13.ForeColor = Color.FromArgb(60, 60, 60);
            cuiBorder13.Location = new Point(736, 438);
            cuiBorder13.Name = "cuiBorder13";
            cuiBorder13.OutlineThickness = 1F;
            cuiBorder13.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder13.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder13.Rounding = new Padding(15);
            cuiBorder13.Size = new Size(165, 43);
            cuiBorder13.TabIndex = 21;
            // 
            // StockNumeric
            // 
            StockNumeric.BackColor = Color.FromArgb(247, 247, 247);
            StockNumeric.BorderStyle = BorderStyle.None;
            StockNumeric.Font = new Font("Segoe UI", 18F);
            StockNumeric.ForeColor = Color.FromArgb(60, 60, 60);
            StockNumeric.Location = new Point(13, 5);
            StockNumeric.Name = "StockNumeric";
            StockNumeric.Size = new Size(139, 35);
            StockNumeric.TabIndex = 0;
            StockNumeric.ValueChanged += StockNumeric_ValueChanged;
            // 
            // cuiLabel2
            // 
            cuiLabel2.BackColor = Color.Transparent;
            cuiLabel2.Content = "Amount\\ in\\ stock";
            cuiLabel2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            cuiLabel2.ForeColor = Color.FromArgb(60, 60, 60);
            cuiLabel2.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            cuiLabel2.Location = new Point(745, 414);
            cuiLabel2.Margin = new Padding(4, 3, 4, 3);
            cuiLabel2.Name = "cuiLabel2";
            cuiLabel2.Size = new Size(152, 18);
            cuiLabel2.TabIndex = 37;
            // 
            // cuiBorder11
            // 
            cuiBorder11.BackColor = Color.Transparent;
            cuiBorder11.Controls.Add(AddImageBtn);
            cuiBorder11.Location = new Point(312, 224);
            cuiBorder11.Name = "cuiBorder11";
            cuiBorder11.OutlineThickness = 1F;
            cuiBorder11.PanelColor = Color.White;
            cuiBorder11.PanelOutlineColor = Color.White;
            cuiBorder11.Rounding = new Padding(15);
            cuiBorder11.Size = new Size(51, 45);
            cuiBorder11.TabIndex = 33;
            // 
            // AddImageBtn
            // 
            AddImageBtn.BackColor = Color.Transparent;
            AddImageBtn.BackgroundImage = Properties.Resources.icons8_плюс_30;
            AddImageBtn.BackgroundImageLayout = ImageLayout.Center;
            AddImageBtn.Content = null;
            AddImageBtn.CornerRadius = 8;
            AddImageBtn.ImageTint = Color.Transparent;
            AddImageBtn.Location = new Point(4, 3);
            AddImageBtn.Margin = new Padding(4, 3, 4, 3);
            AddImageBtn.Name = "AddImageBtn";
            AddImageBtn.Size = new Size(43, 39);
            AddImageBtn.TabIndex = 0;
            AddImageBtn.Click += AddImageBtn_Click;
            // 
            // ProductInfoForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(228, 228, 228);
            ClientSize = new Size(909, 667);
            Controls.Add(cuiLabel2);
            Controls.Add(cuiBorder13);
            Controls.Add(CollectionBorder);
            Controls.Add(IsVintageCheckBox);
            Controls.Add(cuiBorder12);
            Controls.Add(cuiBorder8);
            Controls.Add(releaseBorder);
            Controls.Add(cuiBorder3);
            Controls.Add(cuiBorder7);
            Controls.Add(cuiBorder6);
            Controls.Add(Panel);
            Controls.Add(cuiBorder1);
            Controls.Add(GoBackBtn);
            Controls.Add(ApproveChangesBtn);
            Controls.Add(cuiBorder9);
            Controls.Add(cuiBorder5);
            Controls.Add(cuiBorder4);
            Controls.Add(cuiBorder2);
            Controls.Add(cuiBorder10);
            Controls.Add(cuiSeparator1);
            Controls.Add(TopBarPanel);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "ProductInfoForm";
            Text = "Employees";
            Load += ProductInfoForm_Load;
            TopBarPanel.ResumeLayout(false);
            cuiBorder9.ResumeLayout(false);
            cuiBorder5.ResumeLayout(false);
            cuiBorder5.PerformLayout();
            cuiBorder4.ResumeLayout(false);
            cuiBorder2.ResumeLayout(false);
            cuiBorder10.ResumeLayout(false);
            cuiBorder1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PriceNumeric).EndInit();
            Panel.ResumeLayout(false);
            cuiBorder14.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            cuiBorder6.ResumeLayout(false);
            cuiBorder6.PerformLayout();
            cuiBorder7.ResumeLayout(false);
            cuiBorder7.PerformLayout();
            cuiBorder3.ResumeLayout(false);
            releaseBorder.ResumeLayout(false);
            cuiBorder8.ResumeLayout(false);
            cuiBorder8.PerformLayout();
            cuiBorder12.ResumeLayout(false);
            CollectionBorder.ResumeLayout(false);
            CollectionBorder.PerformLayout();
            cuiBorder13.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)StockNumeric).EndInit();
            cuiBorder11.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CuoreUI.Controls.cuiBorder TopBarPanel;
        private Button BtnClose;
        private Button MinimizeBtn;
        private Button BtnMaximize;
        private CuoreUI.Controls.cuiPictureBox DeleteProductBtn;
        private CuoreUI.Controls.cuiPictureBox GoBackBtn;
        private CuoreUI.Controls.cuiButton ApproveChangesBtn;
        private CuoreUI.Controls.cuiBorder cuiBorder9;
        private CuoreUI.Controls.cuiBorder cuiBorder5;
        private CuoreUI.Controls.cuiBorder cuiBorder4;
        private CuoreUI.Controls.cuiBorder cuiBorder2;
        private CuoreUI.Controls.cuiBorder cuiBorder10;
        private CuoreUI.Controls.cuiSeparator cuiSeparator1;
        private CuoreUI.Controls.cuiBorder cuiBorder1;
        private NumericUpDown PriceNumeric;
        private CuoreUI.Controls.cuiBorder Panel;
        private CuoreUI.Controls.cuiButton NextImg;
        private CuoreUI.Controls.cuiButton PrevImg;
        private PictureBox pictureBox;
        private TextBox NameTxtBox;
        private CuoreUI.Controls.cuiBorder cuiBorder6;
        private TextBox BrandTxtBox;
        private CuoreUI.Controls.cuiBorder cuiBorder7;
        private TextBox MadeOfTxtBox;
        private CuoreUI.Controls.cuiBorder cuiBorder3;
        private CuoreUI.Controls.cuiLabel TagsLbl;
        private CuoreUI.Controls.cuiLabel SizeLbl;
        private CuoreUI.Controls.cuiLabel ConditionLbl;
        private DateTimePicker ReleaseDatePicker;
        private CuoreUI.Controls.cuiBorder releaseBorder;
        private CuoreUI.Controls.cuiLabel OriginCountryLbl;
        private CuoreUI.Controls.cuiBorder cuiBorder8;
        private TextBox OriginTxtBox;
        private CuoreUI.Controls.cuiBorder cuiBorder12;
        private RichTextBox DescriptionTxtBox;
        private CheckBox IsVintageCheckBox;
        private TextBox CollectionNameTxtBox;
        private CuoreUI.Controls.cuiBorder CollectionBorder;
        private CuoreUI.Controls.cuiLabel CollectionNameLbl;
        private CuoreUI.Controls.cuiBorder cuiBorder13;
        private NumericUpDown StockNumeric;
        private CuoreUI.Controls.cuiLabel cuiLabel1;
        private CuoreUI.Controls.cuiLabel cuiLabel2;
        private CuoreUI.Controls.cuiBorder cuiBorder14;
        private CuoreUI.Controls.cuiPictureBox DeleteImageBtn;
        private CuoreUI.Controls.cuiBorder cuiBorder11;
        private CuoreUI.Controls.cuiPictureBox AddImageBtn;
    }
}