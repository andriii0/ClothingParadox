namespace Desktop_App.Products
{
    partial class ProductsForm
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
            cuiBorder2 = new CuoreUI.Controls.cuiBorder();
            SearchBtn = new CuoreUI.Controls.cuiPictureBox();
            cuiBorder1 = new CuoreUI.Controls.cuiBorder();
            SearchTxtBox = new TextBox();
            ProductsPanel = new CuoreUI.Controls.cuiBorder();
            NextPage = new CuoreUI.Controls.cuiButton();
            PrevPage = new CuoreUI.Controls.cuiButton();
            AddProductBtn = new CuoreUI.Controls.cuiPictureBox();
            cuiBorder3 = new CuoreUI.Controls.cuiBorder();
            PageComboBox = new ComboBox();
            TopBarPanel.SuspendLayout();
            cuiBorder2.SuspendLayout();
            cuiBorder1.SuspendLayout();
            cuiBorder3.SuspendLayout();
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
            // cuiBorder2
            // 
            cuiBorder2.Controls.Add(SearchBtn);
            cuiBorder2.Location = new Point(417, 51);
            cuiBorder2.Name = "cuiBorder2";
            cuiBorder2.OutlineThickness = 1F;
            cuiBorder2.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder2.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder2.Rounding = new Padding(15);
            cuiBorder2.Size = new Size(47, 40);
            cuiBorder2.TabIndex = 12;
            // 
            // SearchBtn
            // 
            SearchBtn.BackColor = Color.Transparent;
            SearchBtn.BackgroundImage = Properties.Resources.icons8_search_30__1_;
            SearchBtn.BackgroundImageLayout = ImageLayout.Center;
            SearchBtn.Content = null;
            SearchBtn.CornerRadius = 8;
            SearchBtn.ImageTint = Color.White;
            SearchBtn.Location = new Point(4, 3);
            SearchBtn.Margin = new Padding(4, 3, 4, 3);
            SearchBtn.Name = "SearchBtn";
            SearchBtn.Size = new Size(39, 34);
            SearchBtn.TabIndex = 0;
            SearchBtn.Click += SearchBtn_Click;
            // 
            // cuiBorder1
            // 
            cuiBorder1.Controls.Add(SearchTxtBox);
            cuiBorder1.Location = new Point(12, 51);
            cuiBorder1.Name = "cuiBorder1";
            cuiBorder1.OutlineThickness = 1F;
            cuiBorder1.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder1.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder1.Rounding = new Padding(15);
            cuiBorder1.Size = new Size(399, 40);
            cuiBorder1.TabIndex = 11;
            // 
            // SearchTxtBox
            // 
            SearchTxtBox.BackColor = Color.FromArgb(247, 247, 247);
            SearchTxtBox.BorderStyle = BorderStyle.None;
            SearchTxtBox.Font = new Font("Segoe UI", 18F);
            SearchTxtBox.ForeColor = Color.Black;
            SearchTxtBox.Location = new Point(12, 5);
            SearchTxtBox.Name = "SearchTxtBox";
            SearchTxtBox.PlaceholderText = "Search...";
            SearchTxtBox.Size = new Size(373, 32);
            SearchTxtBox.TabIndex = 0;
            // 
            // ProductsPanel
            // 
            ProductsPanel.AutoScroll = true;
            ProductsPanel.Location = new Point(0, 94);
            ProductsPanel.Name = "ProductsPanel";
            ProductsPanel.OutlineThickness = 1F;
            ProductsPanel.PanelColor = Color.FromArgb(228, 228, 228);
            ProductsPanel.PanelOutlineColor = Color.FromArgb(228, 228, 228);
            ProductsPanel.Rounding = new Padding(8);
            ProductsPanel.Size = new Size(910, 509);
            ProductsPanel.TabIndex = 10;
            // 
            // NextPage
            // 
            NextPage.BackColor = Color.Transparent;
            NextPage.CheckButton = false;
            NextPage.Checked = false;
            NextPage.CheckedBackground = Color.FromArgb(228, 228, 228);
            NextPage.CheckedImageTint = Color.FromArgb(228, 228, 228);
            NextPage.CheckedOutline = Color.FromArgb(228, 228, 228);
            NextPage.Content = ">";
            NextPage.DialogResult = DialogResult.None;
            NextPage.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            NextPage.ForeColor = Color.Black;
            NextPage.HoverBackground = Color.FromArgb(247, 247, 247);
            NextPage.HoveredImageTint = Color.White;
            NextPage.HoverOutline = Color.Empty;
            NextPage.Image = null;
            NextPage.ImageAutoCenter = true;
            NextPage.ImageExpand = new Point(0, 0);
            NextPage.ImageOffset = new Point(0, 0);
            NextPage.ImageTint = Color.White;
            NextPage.Location = new Point(448, 609);
            NextPage.Name = "NextPage";
            NextPage.NormalBackground = Color.FromArgb(247, 247, 247);
            NextPage.NormalOutline = Color.Empty;
            NextPage.OutlineThickness = 1.6F;
            NextPage.PressedBackground = Color.FromArgb(41, 41, 41);
            NextPage.PressedImageTint = Color.White;
            NextPage.PressedOutline = Color.Empty;
            NextPage.Rounding = new Padding(20);
            NextPage.Size = new Size(52, 46);
            NextPage.TabIndex = 15;
            NextPage.TextOffset = new Point(0, 0);
            NextPage.Click += NextPage_Click;
            // 
            // PrevPage
            // 
            PrevPage.BackColor = Color.Transparent;
            PrevPage.CheckButton = false;
            PrevPage.Checked = false;
            PrevPage.CheckedBackground = Color.FromArgb(228, 228, 228);
            PrevPage.CheckedImageTint = Color.FromArgb(228, 228, 228);
            PrevPage.CheckedOutline = Color.FromArgb(228, 228, 228);
            PrevPage.Content = "<";
            PrevPage.DialogResult = DialogResult.None;
            PrevPage.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            PrevPage.ForeColor = Color.Black;
            PrevPage.HoverBackground = Color.FromArgb(247, 247, 247);
            PrevPage.HoveredImageTint = Color.White;
            PrevPage.HoverOutline = Color.Empty;
            PrevPage.Image = null;
            PrevPage.ImageAutoCenter = true;
            PrevPage.ImageExpand = new Point(0, 0);
            PrevPage.ImageOffset = new Point(0, 0);
            PrevPage.ImageTint = Color.White;
            PrevPage.Location = new Point(374, 609);
            PrevPage.Name = "PrevPage";
            PrevPage.NormalBackground = Color.FromArgb(247, 247, 247);
            PrevPage.NormalOutline = Color.Empty;
            PrevPage.OutlineThickness = 1.6F;
            PrevPage.PressedBackground = Color.FromArgb(41, 41, 41);
            PrevPage.PressedImageTint = Color.White;
            PrevPage.PressedOutline = Color.Empty;
            PrevPage.Rounding = new Padding(20);
            PrevPage.Size = new Size(52, 46);
            PrevPage.TabIndex = 14;
            PrevPage.TextOffset = new Point(0, 0);
            PrevPage.Click += PrevPage_Click;
            // 
            // AddProductBtn
            // 
            AddProductBtn.BackColor = Color.Transparent;
            AddProductBtn.BackgroundImage = Properties.Resources.icons8_плюс_30;
            AddProductBtn.BackgroundImageLayout = ImageLayout.Center;
            AddProductBtn.Content = null;
            AddProductBtn.CornerRadius = 8;
            AddProductBtn.ImageTint = Color.White;
            AddProductBtn.Location = new Point(4, 3);
            AddProductBtn.Margin = new Padding(4, 3, 4, 3);
            AddProductBtn.Name = "AddProductBtn";
            AddProductBtn.Size = new Size(39, 34);
            AddProductBtn.TabIndex = 0;
            AddProductBtn.Click += AddProductBtn_Click;
            // 
            // cuiBorder3
            // 
            cuiBorder3.Controls.Add(AddProductBtn);
            cuiBorder3.Location = new Point(711, 51);
            cuiBorder3.Name = "cuiBorder3";
            cuiBorder3.OutlineThickness = 1F;
            cuiBorder3.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder3.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder3.Rounding = new Padding(15);
            cuiBorder3.Size = new Size(47, 40);
            cuiBorder3.TabIndex = 13;
            // 
            // PageComboBox
            // 
            PageComboBox.BackColor = Color.FromArgb(247, 247, 247);
            PageComboBox.Font = new Font("Segoe UI", 18F);
            PageComboBox.ForeColor = Color.Black;
            PageComboBox.FormattingEnabled = true;
            PageComboBox.Location = new Point(764, 51);
            PageComboBox.Name = "PageComboBox";
            PageComboBox.Size = new Size(121, 40);
            PageComboBox.TabIndex = 16;
            PageComboBox.SelectedIndexChanged += PageComboBox_SelectedIndexChanged;
            // 
            // ProductsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(228, 228, 228);
            ClientSize = new Size(909, 667);
            Controls.Add(PageComboBox);
            Controls.Add(NextPage);
            Controls.Add(cuiBorder3);
            Controls.Add(PrevPage);
            Controls.Add(cuiBorder2);
            Controls.Add(cuiBorder1);
            Controls.Add(ProductsPanel);
            Controls.Add(TopBarPanel);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "ProductsForm";
            Text = "Employees";
            TopBarPanel.ResumeLayout(false);
            cuiBorder2.ResumeLayout(false);
            cuiBorder1.ResumeLayout(false);
            cuiBorder1.PerformLayout();
            cuiBorder3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiBorder TopBarPanel;
        private Button BtnClose;
        private Button MinimizeBtn;
        private Button BtnMaximize;
        private CuoreUI.Controls.cuiBorder cuiBorder2;
        private CuoreUI.Controls.cuiPictureBox SearchBtn;
        private CuoreUI.Controls.cuiBorder cuiBorder1;
        private TextBox SearchTxtBox;
        private CuoreUI.Controls.cuiBorder ProductsPanel;
        private CuoreUI.Controls.cuiPictureBox AddProductBtn;
        private CuoreUI.Controls.cuiBorder cuiBorder3;
        private CuoreUI.Controls.cuiButton NextPage;
        private CuoreUI.Controls.cuiButton PrevPage;
        private ComboBox PageComboBox;
    }
}