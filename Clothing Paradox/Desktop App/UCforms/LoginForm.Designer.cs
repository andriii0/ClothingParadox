namespace Desktop_App.UCforms
{
    partial class LoginForm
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
            SubmitButton = new CuoreUI.Controls.cuiButton();
            PasswordTxtBox = new TextBox();
            LoginTxtBox = new TextBox();
            WelcomeLabel = new CuoreUI.Controls.cuiLabel();
            PictureBox = new CuoreUI.Controls.cuiPictureBox();
            SuspendLayout();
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
            SubmitButton.Location = new Point(636, 391);
            SubmitButton.Name = "SubmitButton";
            SubmitButton.NormalBackground = Color.FromArgb(251, 133, 0);
            SubmitButton.NormalOutline = Color.Empty;
            SubmitButton.OutlineThickness = 1.6F;
            SubmitButton.PressedBackground = Color.FromArgb(255, 183, 3);
            SubmitButton.PressedImageTint = Color.White;
            SubmitButton.PressedOutline = Color.Empty;
            SubmitButton.Rounding = new Padding(8);
            SubmitButton.Size = new Size(313, 74);
            SubmitButton.TabIndex = 9;
            SubmitButton.TextOffset = new Point(0, 0);
            SubmitButton.Click += SubmitButton_Click;
            // 
            // PasswordTxtBox
            // 
            PasswordTxtBox.Font = new Font("Yu Gothic UI", 24F);
            PasswordTxtBox.Location = new Point(597, 255);
            PasswordTxtBox.Name = "PasswordTxtBox";
            PasswordTxtBox.PasswordChar = '*';
            PasswordTxtBox.PlaceholderText = "Password";
            PasswordTxtBox.Size = new Size(402, 50);
            PasswordTxtBox.TabIndex = 8;
            // 
            // LoginTxtBox
            // 
            LoginTxtBox.Font = new Font("Yu Gothic UI", 24F);
            LoginTxtBox.Location = new Point(597, 164);
            LoginTxtBox.Name = "LoginTxtBox";
            LoginTxtBox.PlaceholderText = "Login/Email";
            LoginTxtBox.Size = new Size(402, 50);
            LoginTxtBox.TabIndex = 7;
            // 
            // WelcomeLabel
            // 
            WelcomeLabel.Content = "Welcome\\ to\\ Clothing\\ Paradox\\ App!";
            WelcomeLabel.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 204);
            WelcomeLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center;
            WelcomeLabel.Location = new Point(581, 39);
            WelcomeLabel.Margin = new Padding(4, 3, 4, 3);
            WelcomeLabel.Name = "WelcomeLabel";
            WelcomeLabel.Size = new Size(452, 42);
            WelcomeLabel.TabIndex = 6;
            // 
            // PictureBox
            // 
            PictureBox.Content = Properties.Resources.shop_clothing_clothes_shop_hanger_modern_shop_boutique_scaled_e1648594589180;
            PictureBox.CornerRadius = 8;
            PictureBox.ImageTint = Color.White;
            PictureBox.Location = new Point(-4, -6);
            PictureBox.Margin = new Padding(4, 3, 4, 3);
            PictureBox.Name = "PictureBox";
            PictureBox.Size = new Size(577, 545);
            PictureBox.TabIndex = 5;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(142, 202, 230);
            Controls.Add(SubmitButton);
            Controls.Add(PasswordTxtBox);
            Controls.Add(LoginTxtBox);
            Controls.Add(WelcomeLabel);
            Controls.Add(PictureBox);
            Name = "LoginForm";
            Size = new Size(1029, 533);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CuoreUI.Controls.cuiButton SubmitButton;
        private TextBox PasswordTxtBox;
        private TextBox LoginTxtBox;
        private CuoreUI.Controls.cuiLabel WelcomeLabel;
        private CuoreUI.Controls.cuiPictureBox PictureBox;
    }
}
