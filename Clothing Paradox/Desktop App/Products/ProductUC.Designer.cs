namespace Desktop_App.Products
{
    partial class ProductUC
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            Panel = new CuoreUI.Controls.cuiBorder();
            NextImg = new CuoreUI.Controls.cuiButton();
            PrevImg = new CuoreUI.Controls.cuiButton();
            pictureBox = new PictureBox();
            Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // Panel
            // 
            Panel.Controls.Add(NextImg);
            Panel.Controls.Add(PrevImg);
            Panel.Controls.Add(pictureBox);
            Panel.Location = new Point(0, 0);
            Panel.Name = "Panel";
            Panel.OutlineThickness = 1F;
            Panel.PanelColor = Color.FromArgb(232, 232, 232);
            Panel.PanelOutlineColor = Color.FromArgb(232, 232, 232);
            Panel.Rounding = new Padding(20);
            Panel.Size = new Size(434, 291);
            Panel.TabIndex = 0;
            // 
            // NextImg
            // 
            NextImg.CheckButton = false;
            NextImg.Checked = false;
            NextImg.CheckedBackground = Color.FromArgb(228, 228, 228);
            NextImg.CheckedImageTint = Color.FromArgb(228, 228, 228);
            NextImg.CheckedOutline = Color.FromArgb(228, 228, 228);
            NextImg.Content = ">";
            NextImg.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            NextImg.ForeColor = Color.Black;
            NextImg.HoverBackground = Color.FromArgb(247, 247, 247);
            NextImg.HoveredImageTint = Color.White;
            NextImg.HoverOutline = Color.Empty;
            NextImg.Image = null;
            NextImg.ImageAutoCenter = true;
            NextImg.ImageExpand = new Point(0, 0);
            NextImg.ImageOffset = new Point(0, 0);
            NextImg.ImageTint = Color.White;
            NextImg.Location = new Point(218, 221);
            NextImg.Name = "NextImg";
            NextImg.NormalBackground = Color.FromArgb(247, 247, 247);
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
            PrevImg.CheckButton = false;
            PrevImg.Checked = false;
            PrevImg.CheckedBackground = Color.FromArgb(228, 228, 228);
            PrevImg.CheckedImageTint = Color.FromArgb(228, 228, 228);
            PrevImg.CheckedOutline = Color.FromArgb(228, 228, 228);
            PrevImg.Content = "<";
            PrevImg.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            PrevImg.ForeColor = Color.Black;
            PrevImg.HoverBackground = Color.FromArgb(247, 247, 247);
            PrevImg.HoveredImageTint = Color.White;
            PrevImg.HoverOutline = Color.Empty;
            PrevImg.Image = null;
            PrevImg.ImageAutoCenter = true;
            PrevImg.ImageExpand = new Point(0, 0);
            PrevImg.ImageOffset = new Point(0, 0);
            PrevImg.ImageTint = Color.White;
            PrevImg.Location = new Point(139, 221);
            PrevImg.Name = "PrevImg";
            PrevImg.NormalBackground = Color.FromArgb(247, 247, 247);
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
            pictureBox.BackColor = Color.Transparent;
            pictureBox.BackgroundImage = Properties.Resources.general_img_portrait;
            pictureBox.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox.Location = new Point(3, 16);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(428, 174);
            pictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox.TabIndex = 0;
            pictureBox.TabStop = false;
            pictureBox.Click += pictureBox_Click;
            // 
            // ProductUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(Panel);
            Name = "ProductUC";
            Size = new Size(434, 291);
            Load += ProductUC_Load;
            Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiBorder Panel;
        private PictureBox pictureBox;
        private CuoreUI.Controls.cuiButton PrevImg;
        private CuoreUI.Controls.cuiButton NextImg;
    }
}
