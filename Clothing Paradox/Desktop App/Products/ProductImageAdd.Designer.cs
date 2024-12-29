namespace Desktop_App.Products
{
    partial class ProductImageAdd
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
            cuiBorder5 = new CuoreUI.Controls.cuiBorder();
            LinkTxtBox = new TextBox();
            ApproveBtn = new CuoreUI.Controls.cuiButton();
            cuiBorder5.SuspendLayout();
            SuspendLayout();
            // 
            // cuiBorder5
            // 
            cuiBorder5.Controls.Add(LinkTxtBox);
            cuiBorder5.ForeColor = Color.FromArgb(60, 60, 60);
            cuiBorder5.Location = new Point(36, 81);
            cuiBorder5.Name = "cuiBorder5";
            cuiBorder5.OutlineThickness = 1F;
            cuiBorder5.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder5.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder5.Rounding = new Padding(15);
            cuiBorder5.Size = new Size(433, 44);
            cuiBorder5.TabIndex = 44;
            // 
            // LinkTxtBox
            // 
            LinkTxtBox.BackColor = Color.FromArgb(247, 247, 247);
            LinkTxtBox.BorderStyle = BorderStyle.None;
            LinkTxtBox.Font = new Font("Segoe UI", 18F);
            LinkTxtBox.ForeColor = Color.Black;
            LinkTxtBox.Location = new Point(3, 8);
            LinkTxtBox.Name = "LinkTxtBox";
            LinkTxtBox.PlaceholderText = "Image link";
            LinkTxtBox.Size = new Size(415, 32);
            LinkTxtBox.TabIndex = 1;
            // 
            // ApproveBtn
            // 
            ApproveBtn.CheckButton = false;
            ApproveBtn.Checked = false;
            ApproveBtn.CheckedBackground = Color.FromArgb(52, 153, 106);
            ApproveBtn.CheckedImageTint = Color.White;
            ApproveBtn.CheckedOutline = Color.FromArgb(52, 153, 106);
            ApproveBtn.Content = "Add an image";
            ApproveBtn.DialogResult = DialogResult.None;
            ApproveBtn.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold);
            ApproveBtn.ForeColor = Color.White;
            ApproveBtn.HoverBackground = Color.FromArgb(82, 183, 136);
            ApproveBtn.HoveredImageTint = Color.White;
            ApproveBtn.HoverOutline = Color.Empty;
            ApproveBtn.Image = Properties.Resources.icons8_checked_501;
            ApproveBtn.ImageAutoCenter = true;
            ApproveBtn.ImageExpand = new Point(0, 0);
            ApproveBtn.ImageOffset = new Point(0, 0);
            ApproveBtn.ImageTint = Color.White;
            ApproveBtn.Location = new Point(39, 145);
            ApproveBtn.Name = "ApproveBtn";
            ApproveBtn.NormalBackground = Color.FromArgb(82, 183, 136);
            ApproveBtn.NormalOutline = Color.Empty;
            ApproveBtn.OutlineThickness = 1.6F;
            ApproveBtn.PressedBackground = Color.FromArgb(52, 153, 106);
            ApproveBtn.PressedImageTint = Color.White;
            ApproveBtn.PressedOutline = Color.Empty;
            ApproveBtn.Rounding = new Padding(8);
            ApproveBtn.Size = new Size(430, 47);
            ApproveBtn.TabIndex = 52;
            ApproveBtn.TextOffset = new Point(0, 0);
            ApproveBtn.Click += ApproveBtn_Click;
            // 
            // ProductImageAdd
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(531, 204);
            Controls.Add(ApproveBtn);
            Controls.Add(cuiBorder5);
            Name = "ProductImageAdd";
            Text = "ProductImageAdd";
            cuiBorder5.ResumeLayout(false);
            cuiBorder5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiBorder cuiBorder5;
        private TextBox LinkTxtBox;
        private CuoreUI.Controls.cuiButton ApproveBtn;
    }
}