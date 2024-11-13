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
            DeleteUserBtn = new CuoreUI.Controls.cuiPictureBox();
            GoBackBtn = new CuoreUI.Controls.cuiPictureBox();
            ApproveChangesBtn = new CuoreUI.Controls.cuiButton();
            cuiBorder9 = new CuoreUI.Controls.cuiBorder();
            cuiBorder5 = new CuoreUI.Controls.cuiBorder();
            NameTxtBox = new TextBox();
            cuiBorder4 = new CuoreUI.Controls.cuiBorder();
            cuiBorder2 = new CuoreUI.Controls.cuiBorder();
            cuiBorder10 = new CuoreUI.Controls.cuiBorder();
            cuiSeparator1 = new CuoreUI.Controls.cuiSeparator();
            cuiBorder1 = new CuoreUI.Controls.cuiBorder();
            PriceNumeric = new NumericUpDown();
            Panel = new CuoreUI.Controls.cuiBorder();
            NextImg = new CuoreUI.Controls.cuiButton();
            PrevImg = new CuoreUI.Controls.cuiButton();
            pictureBox = new PictureBox();
            DescriptionTxtBox = new CuoreUI.Controls.cuiTextBox2();
            cuiBorder6 = new CuoreUI.Controls.cuiBorder();
            BrandTxtBox = new TextBox();
            cuiBorder7 = new CuoreUI.Controls.cuiBorder();
            MadeOfTxtBox = new TextBox();
            cuiBorder3 = new CuoreUI.Controls.cuiBorder();
            TagsLbl = new CuoreUI.Controls.cuiLabel();
            SizeComboBox = new ComboBox();
            cuiBorder8 = new CuoreUI.Controls.cuiBorder();
            comboBox1 = new ComboBox();
            cuiBorder11 = new CuoreUI.Controls.cuiBorder();
            TagsComboBox = new ComboBox();
            comboBox3 = new ComboBox();
            cuiBorder12 = new CuoreUI.Controls.cuiBorder();
            ConditionComboBox = new ComboBox();
            comboBox4 = new ComboBox();
            cuiBorder13 = new CuoreUI.Controls.cuiBorder();
            ReleaseDatePicker = new DateTimePicker();
            TopBarPanel.SuspendLayout();
            cuiBorder9.SuspendLayout();
            cuiBorder5.SuspendLayout();
            cuiBorder1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PriceNumeric).BeginInit();
            Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            cuiBorder6.SuspendLayout();
            cuiBorder7.SuspendLayout();
            cuiBorder3.SuspendLayout();
            cuiBorder8.SuspendLayout();
            cuiBorder11.SuspendLayout();
            cuiBorder12.SuspendLayout();
            cuiBorder13.SuspendLayout();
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
            // DeleteUserBtn
            // 
            DeleteUserBtn.BackColor = Color.Transparent;
            DeleteUserBtn.BackgroundImage = Properties.Resources.icons8_мусор_50;
            DeleteUserBtn.BackgroundImageLayout = ImageLayout.Center;
            DeleteUserBtn.Content = null;
            DeleteUserBtn.CornerRadius = 8;
            DeleteUserBtn.ImageTint = Color.White;
            DeleteUserBtn.Location = new Point(4, 3);
            DeleteUserBtn.Margin = new Padding(4, 3, 4, 3);
            DeleteUserBtn.Name = "DeleteUserBtn";
            DeleteUserBtn.Size = new Size(57, 59);
            DeleteUserBtn.TabIndex = 0;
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
            // 
            // ApproveChangesBtn
            // 
            ApproveChangesBtn.CheckButton = false;
            ApproveChangesBtn.Checked = false;
            ApproveChangesBtn.CheckedBackground = Color.FromArgb(52, 153, 106);
            ApproveChangesBtn.CheckedImageTint = Color.White;
            ApproveChangesBtn.CheckedOutline = Color.FromArgb(52, 153, 106);
            ApproveChangesBtn.Content = "Approve changes";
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
            ApproveChangesBtn.Location = new Point(542, 495);
            ApproveChangesBtn.Name = "ApproveChangesBtn";
            ApproveChangesBtn.NormalBackground = Color.FromArgb(82, 183, 136);
            ApproveChangesBtn.NormalOutline = Color.Empty;
            ApproveChangesBtn.OutlineThickness = 1.6F;
            ApproveChangesBtn.PressedBackground = Color.FromArgb(52, 153, 106);
            ApproveChangesBtn.PressedImageTint = Color.White;
            ApproveChangesBtn.PressedOutline = Color.Empty;
            ApproveChangesBtn.Rounding = new Padding(8);
            ApproveChangesBtn.Size = new Size(354, 50);
            ApproveChangesBtn.TabIndex = 27;
            ApproveChangesBtn.TextOffset = new Point(0, 0);
            ApproveChangesBtn.Click += ApproveChangesBtn_Click;
            // 
            // cuiBorder9
            // 
            cuiBorder9.Controls.Add(DeleteUserBtn);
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
            cuiBorder4.Location = new Point(637, 607);
            cuiBorder4.Name = "cuiBorder4";
            cuiBorder4.OutlineThickness = 1F;
            cuiBorder4.PanelColor = Color.FromArgb(87, 140, 235);
            cuiBorder4.PanelOutlineColor = Color.FromArgb(87, 140, 235);
            cuiBorder4.Rounding = new Padding(15);
            cuiBorder4.Size = new Size(255, 57);
            cuiBorder4.TabIndex = 18;
            // 
            // cuiBorder2
            // 
            cuiBorder2.Location = new Point(325, 607);
            cuiBorder2.Name = "cuiBorder2";
            cuiBorder2.OutlineThickness = 1F;
            cuiBorder2.PanelColor = Color.FromArgb(87, 188, 144);
            cuiBorder2.PanelOutlineColor = Color.FromArgb(87, 188, 144);
            cuiBorder2.Rounding = new Padding(15);
            cuiBorder2.Size = new Size(255, 57);
            cuiBorder2.TabIndex = 16;
            // 
            // cuiBorder10
            // 
            cuiBorder10.Location = new Point(21, 607);
            cuiBorder10.Name = "cuiBorder10";
            cuiBorder10.OutlineThickness = 1F;
            cuiBorder10.PanelColor = Color.FromArgb(235, 87, 87);
            cuiBorder10.PanelOutlineColor = Color.FromArgb(235, 87, 87);
            cuiBorder10.Rounding = new Padding(15);
            cuiBorder10.Size = new Size(255, 57);
            cuiBorder10.TabIndex = 15;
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
            cuiBorder1.Controls.Add(PriceNumeric);
            cuiBorder1.Location = new Point(13, 490);
            cuiBorder1.Name = "cuiBorder1";
            cuiBorder1.OutlineThickness = 1F;
            cuiBorder1.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder1.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder1.Rounding = new Padding(15);
            cuiBorder1.Size = new Size(217, 47);
            cuiBorder1.TabIndex = 20;
            // 
            // PriceNumeric
            // 
            PriceNumeric.BackColor = Color.FromArgb(247, 247, 247);
            PriceNumeric.BorderStyle = BorderStyle.None;
            PriceNumeric.Font = new Font("Segoe UI", 18F);
            PriceNumeric.ForeColor = Color.FromArgb(60, 60, 60);
            PriceNumeric.Location = new Point(8, 5);
            PriceNumeric.Name = "PriceNumeric";
            PriceNumeric.Size = new Size(196, 35);
            PriceNumeric.TabIndex = 0;
            // 
            // Panel
            // 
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
            // NextImg
            // 
            NextImg.BackColor = Color.FromArgb(247, 247, 247);
            NextImg.CheckButton = false;
            NextImg.Checked = false;
            NextImg.CheckedBackground = Color.FromArgb(60, 60, 60);
            NextImg.CheckedImageTint = Color.FromArgb(60, 60, 60);
            NextImg.CheckedOutline = Color.FromArgb(60, 60, 60);
            NextImg.Content = ">";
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
            pictureBox.Image = Properties.Resources._1;
            pictureBox.Location = new Point(3, 3);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(428, 214);
            pictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox.TabIndex = 0;
            pictureBox.TabStop = false;
            // 
            // DescriptionTxtBox
            // 
            DescriptionTxtBox.BackColor = Color.FromArgb(247, 247, 247);
            DescriptionTxtBox.BorderColor = Color.Transparent;
            DescriptionTxtBox.BorderFocusColor = Color.Transparent;
            DescriptionTxtBox.BorderSize = 1;
            DescriptionTxtBox.Content = "";
            DescriptionTxtBox.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            DescriptionTxtBox.ForeColor = Color.Black;
            DescriptionTxtBox.Location = new Point(465, 120);
            DescriptionTxtBox.Margin = new Padding(4);
            DescriptionTxtBox.Multiline = false;
            DescriptionTxtBox.Name = "DescriptionTxtBox";
            DescriptionTxtBox.Padding = new Padding(32, 111, 32, 0);
            DescriptionTxtBox.PasswordChar = false;
            DescriptionTxtBox.PlaceholderColor = Color.DimGray;
            DescriptionTxtBox.PlaceholderText = "Desctiption";
            DescriptionTxtBox.Rounding = 8;
            DescriptionTxtBox.Size = new Size(431, 254);
            DescriptionTxtBox.TabIndex = 0;
            DescriptionTxtBox.TextOffset = new Size(0, 0);
            DescriptionTxtBox.UnderlinedStyle = false;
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
            BrandTxtBox.ForeColor = Color.Black;
            BrandTxtBox.Location = new Point(3, 8);
            BrandTxtBox.Name = "BrandTxtBox";
            BrandTxtBox.PlaceholderText = "Brand";
            BrandTxtBox.Size = new Size(415, 32);
            BrandTxtBox.TabIndex = 1;
            // 
            // cuiBorder7
            // 
            cuiBorder7.Controls.Add(MadeOfTxtBox);
            cuiBorder7.Location = new Point(462, 392);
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
            MadeOfTxtBox.ForeColor = Color.Black;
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
            TagsLbl.Content = "Tags";
            TagsLbl.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            TagsLbl.ForeColor = Color.FromArgb(60, 60, 60);
            TagsLbl.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            TagsLbl.Location = new Point(4, 4);
            TagsLbl.Margin = new Padding(4, 3, 4, 3);
            TagsLbl.Name = "TagsLbl";
            TagsLbl.Size = new Size(740, 36);
            TagsLbl.TabIndex = 28;
            TagsLbl.Visible = false;
            // 
            // SizeComboBox
            // 
            SizeComboBox.BackColor = Color.FromArgb(247, 247, 247);
            SizeComboBox.Font = new Font("Segoe UI", 18F);
            SizeComboBox.ForeColor = Color.FromArgb(60, 60, 60);
            SizeComboBox.FormattingEnabled = true;
            SizeComboBox.Location = new Point(15, 4);
            SizeComboBox.Name = "SizeComboBox";
            SizeComboBox.Size = new Size(180, 40);
            SizeComboBox.TabIndex = 0;
            SizeComboBox.Text = "Size";
            // 
            // cuiBorder8
            // 
            cuiBorder8.Controls.Add(comboBox1);
            cuiBorder8.Controls.Add(SizeComboBox);
            cuiBorder8.Location = new Point(236, 490);
            cuiBorder8.Name = "cuiBorder8";
            cuiBorder8.OutlineThickness = 1F;
            cuiBorder8.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder8.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder8.Rounding = new Padding(15);
            cuiBorder8.Size = new Size(211, 47);
            cuiBorder8.TabIndex = 21;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.FromArgb(247, 247, 247);
            comboBox1.Font = new Font("Segoe UI", 18F);
            comboBox1.ForeColor = Color.FromArgb(60, 60, 60);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(15, 3);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(180, 40);
            comboBox1.TabIndex = 1;
            comboBox1.Text = "Size";
            // 
            // cuiBorder11
            // 
            cuiBorder11.Controls.Add(TagsComboBox);
            cuiBorder11.Controls.Add(comboBox3);
            cuiBorder11.Location = new Point(13, 543);
            cuiBorder11.Name = "cuiBorder11";
            cuiBorder11.OutlineThickness = 1F;
            cuiBorder11.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder11.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder11.Rounding = new Padding(15);
            cuiBorder11.Size = new Size(217, 47);
            cuiBorder11.TabIndex = 22;
            // 
            // TagsComboBox
            // 
            TagsComboBox.BackColor = Color.FromArgb(247, 247, 247);
            TagsComboBox.Font = new Font("Segoe UI", 18F);
            TagsComboBox.ForeColor = Color.FromArgb(60, 60, 60);
            TagsComboBox.FormattingEnabled = true;
            TagsComboBox.Location = new Point(8, 3);
            TagsComboBox.Name = "TagsComboBox";
            TagsComboBox.Size = new Size(196, 40);
            TagsComboBox.TabIndex = 1;
            TagsComboBox.Text = "Tags";
            // 
            // comboBox3
            // 
            comboBox3.BackColor = Color.FromArgb(247, 247, 247);
            comboBox3.Font = new Font("Segoe UI", 18F);
            comboBox3.ForeColor = Color.FromArgb(60, 60, 60);
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(15, 4);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(180, 40);
            comboBox3.TabIndex = 0;
            comboBox3.Text = "Size";
            // 
            // cuiBorder12
            // 
            cuiBorder12.Controls.Add(ConditionComboBox);
            cuiBorder12.Controls.Add(comboBox4);
            cuiBorder12.Location = new Point(236, 547);
            cuiBorder12.Name = "cuiBorder12";
            cuiBorder12.OutlineThickness = 1F;
            cuiBorder12.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder12.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder12.Rounding = new Padding(15);
            cuiBorder12.Size = new Size(211, 47);
            cuiBorder12.TabIndex = 23;
            // 
            // ConditionComboBox
            // 
            ConditionComboBox.BackColor = Color.FromArgb(247, 247, 247);
            ConditionComboBox.Font = new Font("Segoe UI", 18F);
            ConditionComboBox.ForeColor = Color.FromArgb(60, 60, 60);
            ConditionComboBox.FormattingEnabled = true;
            ConditionComboBox.Location = new Point(15, 3);
            ConditionComboBox.Name = "ConditionComboBox";
            ConditionComboBox.Size = new Size(180, 40);
            ConditionComboBox.TabIndex = 1;
            ConditionComboBox.Text = "Condition";
            // 
            // comboBox4
            // 
            comboBox4.BackColor = Color.FromArgb(247, 247, 247);
            comboBox4.Font = new Font("Segoe UI", 18F);
            comboBox4.ForeColor = Color.FromArgb(60, 60, 60);
            comboBox4.FormattingEnabled = true;
            comboBox4.Location = new Point(15, 4);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(180, 40);
            comboBox4.TabIndex = 0;
            comboBox4.Text = "Size";
            // 
            // cuiBorder13
            // 
            cuiBorder13.Controls.Add(ReleaseDatePicker);
            cuiBorder13.Location = new Point(462, 449);
            cuiBorder13.Name = "cuiBorder13";
            cuiBorder13.OutlineThickness = 1F;
            cuiBorder13.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder13.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder13.Rounding = new Padding(15);
            cuiBorder13.Size = new Size(300, 43);
            cuiBorder13.TabIndex = 31;
            // 
            // ReleaseDatePicker
            // 
            ReleaseDatePicker.CalendarForeColor = Color.FromArgb(60, 60, 60);
            ReleaseDatePicker.CalendarMonthBackground = Color.FromArgb(247, 247, 247);
            ReleaseDatePicker.CalendarTitleBackColor = Color.FromArgb(60, 60, 60);
            ReleaseDatePicker.CalendarTitleForeColor = Color.FromArgb(60, 60, 60);
            ReleaseDatePicker.Font = new Font("Segoe UI", 18F);
            ReleaseDatePicker.Location = new Point(16, 3);
            ReleaseDatePicker.Name = "ReleaseDatePicker";
            ReleaseDatePicker.Size = new Size(271, 39);
            ReleaseDatePicker.TabIndex = 13;
            // 
            // ProductInfoForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(228, 228, 228);
            ClientSize = new Size(909, 667);
            Controls.Add(cuiBorder13);
            Controls.Add(cuiBorder12);
            Controls.Add(cuiBorder11);
            Controls.Add(cuiBorder8);
            Controls.Add(cuiBorder3);
            Controls.Add(cuiBorder7);
            Controls.Add(cuiBorder6);
            Controls.Add(DescriptionTxtBox);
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
            TopBarPanel.ResumeLayout(false);
            cuiBorder9.ResumeLayout(false);
            cuiBorder5.ResumeLayout(false);
            cuiBorder5.PerformLayout();
            cuiBorder1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PriceNumeric).EndInit();
            Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            cuiBorder6.ResumeLayout(false);
            cuiBorder6.PerformLayout();
            cuiBorder7.ResumeLayout(false);
            cuiBorder7.PerformLayout();
            cuiBorder3.ResumeLayout(false);
            cuiBorder8.ResumeLayout(false);
            cuiBorder11.ResumeLayout(false);
            cuiBorder12.ResumeLayout(false);
            cuiBorder13.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiBorder TopBarPanel;
        private Button BtnClose;
        private Button MinimizeBtn;
        private Button BtnMaximize;
        private CuoreUI.Controls.cuiPictureBox DeleteUserBtn;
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
        private CuoreUI.Controls.cuiTextBox2 DescriptionTxtBox;
        private CuoreUI.Controls.cuiBorder cuiBorder6;
        private TextBox BrandTxtBox;
        private CuoreUI.Controls.cuiBorder cuiBorder7;
        private TextBox MadeOfTxtBox;
        private CuoreUI.Controls.cuiBorder cuiBorder3;
        private CuoreUI.Controls.cuiLabel TagsLbl;
        private ComboBox SizeComboBox;
        private CuoreUI.Controls.cuiBorder cuiBorder8;
        private ComboBox comboBox1;
        private CuoreUI.Controls.cuiBorder cuiBorder11;
        private ComboBox TagsComboBox;
        private ComboBox comboBox3;
        private CuoreUI.Controls.cuiBorder cuiBorder12;
        private ComboBox ConditionComboBox;
        private ComboBox comboBox4;
        private CuoreUI.Controls.cuiBorder cuiBorder13;
        private DateTimePicker ReleaseDatePicker;
    }
}