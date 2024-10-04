namespace Desktop_App
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PictureBox = new CuoreUI.Controls.cuiPictureBox();
            WelcomeLabel = new CuoreUI.Controls.cuiLabel();
            LoginTxtBox = new TextBox();
            PasswordTxtBox = new TextBox();
            SubmitButton = new CuoreUI.Controls.cuiButton();
            SuspendLayout();
            // 
            // PictureBox
            // 
            PictureBox.Content = Properties.Resources.shop_clothing_clothes_shop_hanger_modern_shop_boutique_scaled_e1648594589180;
            PictureBox.CornerRadius = 8;
            PictureBox.ImageTint = Color.White;
            PictureBox.Location = new Point(-26, -33);
            PictureBox.Margin = new Padding(4, 3, 4, 3);
            PictureBox.Name = "PictureBox";
            PictureBox.Size = new Size(577, 545);
            PictureBox.TabIndex = 0;
            // 
            // WelcomeLabel
            // 
            WelcomeLabel.Content = "Welcome\\ to\\ Clothing\\ Paradox\\ App!";
            WelcomeLabel.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 204);
            WelcomeLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center;
            WelcomeLabel.Location = new Point(559, 12);
            WelcomeLabel.Margin = new Padding(4, 3, 4, 3);
            WelcomeLabel.Name = "WelcomeLabel";
            WelcomeLabel.Size = new Size(452, 42);
            WelcomeLabel.TabIndex = 1;
            // 
            // LoginTxtBox
            // 
            LoginTxtBox.Font = new Font("Yu Gothic UI", 24F);
            LoginTxtBox.Location = new Point(575, 137);
            LoginTxtBox.Name = "LoginTxtBox";
            LoginTxtBox.PlaceholderText = "Login/Email";
            LoginTxtBox.Size = new Size(402, 50);
            LoginTxtBox.TabIndex = 2;
            // 
            // PasswordTxtBox
            // 
            PasswordTxtBox.Font = new Font("Yu Gothic UI", 24F);
            PasswordTxtBox.Location = new Point(575, 228);
            PasswordTxtBox.Name = "PasswordTxtBox";
            PasswordTxtBox.PasswordChar = '*';
            PasswordTxtBox.PlaceholderText = "Password";
            PasswordTxtBox.Size = new Size(402, 50);
            PasswordTxtBox.TabIndex = 3;
            // 
            // SubmitButton
            // 
            SubmitButton.CheckButton = false;
            SubmitButton.Checked = false;
            SubmitButton.CheckedBackground = Color.FromArgb(251, 153, 100);
            SubmitButton.CheckedImageTint = Color.White;
            SubmitButton.CheckedOutline = Color.FromArgb(251, 153, 100);
            SubmitButton.Content = "Submit";
            SubmitButton.Font = new Font("Yu Gothic UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SubmitButton.ForeColor = Color.White;
            SubmitButton.HoverBackground = Color.FromArgb(251, 153, 100);
            SubmitButton.HoveredImageTint = Color.White;
            SubmitButton.HoverOutline = Color.Empty;
            SubmitButton.Image = null;
            SubmitButton.ImageAutoCenter = true;
            SubmitButton.ImageExpand = new Point(0, 0);
            SubmitButton.ImageOffset = new Point(0, 0);
            SubmitButton.ImageTint = Color.White;
            SubmitButton.Location = new Point(614, 364);
            SubmitButton.Name = "SubmitButton";
            SubmitButton.NormalBackground = Color.FromArgb(251, 133, 0);
            SubmitButton.NormalOutline = Color.Empty;
            SubmitButton.OutlineThickness = 1.6F;
            SubmitButton.PressedBackground = Color.FromArgb(255, 183, 3);
            SubmitButton.PressedImageTint = Color.White;
            SubmitButton.PressedOutline = Color.Empty;
            SubmitButton.Rounding = new Padding(8);
            SubmitButton.Size = new Size(313, 74);
            SubmitButton.TabIndex = 4;
            SubmitButton.TextOffset = new Point(0, 0);
            SubmitButton.Click += SubmitButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(142, 202, 230);
            ClientSize = new Size(1013, 494);
            Controls.Add(SubmitButton);
            Controls.Add(PasswordTxtBox);
            Controls.Add(LoginTxtBox);
            Controls.Add(WelcomeLabel);
            Controls.Add(PictureBox);
            Name = "MainForm";
            Text = "Clothing Paradox";
            Load += MainForm_Load;
            Resize += MainForm_Resize;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private CuoreUI.Controls.cuiPictureBox PictureBox;
        private CuoreUI.Controls.cuiLabel WelcomeLabel;
        private TextBox LoginTxtBox;
        private TextBox PasswordTxtBox;
        private CuoreUI.Controls.cuiButton SubmitButton;
    }
}
