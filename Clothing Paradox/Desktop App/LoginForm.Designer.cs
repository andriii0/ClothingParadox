namespace Desktop_App
{
    partial class LoginForm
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
            LoginTxtBox = new TextBox();
            PasswordTxtBox = new TextBox();
            SubmitButton = new CuoreUI.Controls.cuiButton();
            cuiSeparator1 = new CuoreUI.Controls.cuiSeparator();
            cuiBorder5 = new CuoreUI.Controls.cuiBorder();
            cuiBorder1 = new CuoreUI.Controls.cuiBorder();
            cuiBorder2 = new CuoreUI.Controls.cuiBorder();
            pictureBox1 = new PictureBox();
            cuiBorder5.SuspendLayout();
            cuiBorder1.SuspendLayout();
            cuiBorder2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // PictureBox
            // 
            PictureBox.Content = Properties.Resources._Lined____Almirah_closet_clothing_cupboard;
            PictureBox.CornerRadius = 8;
            PictureBox.ImageTint = Color.White;
            PictureBox.Location = new Point(-26, -36);
            PictureBox.Margin = new Padding(4, 3, 4, 3);
            PictureBox.Name = "PictureBox";
            PictureBox.Size = new Size(534, 548);
            PictureBox.TabIndex = 0;
            // 
            // LoginTxtBox
            // 
            LoginTxtBox.BackColor = Color.FromArgb(247, 247, 247);
            LoginTxtBox.BorderStyle = BorderStyle.None;
            LoginTxtBox.Font = new Font("Yu Gothic UI", 24F);
            LoginTxtBox.Location = new Point(15, 5);
            LoginTxtBox.Name = "LoginTxtBox";
            LoginTxtBox.PlaceholderText = "Email";
            LoginTxtBox.Size = new Size(376, 43);
            LoginTxtBox.TabIndex = 2;
            // 
            // PasswordTxtBox
            // 
            PasswordTxtBox.BackColor = Color.FromArgb(247, 247, 247);
            PasswordTxtBox.BorderStyle = BorderStyle.None;
            PasswordTxtBox.Font = new Font("Yu Gothic UI", 24F);
            PasswordTxtBox.Location = new Point(15, 5);
            PasswordTxtBox.Name = "PasswordTxtBox";
            PasswordTxtBox.PasswordChar = '*';
            PasswordTxtBox.PlaceholderText = "Password";
            PasswordTxtBox.Size = new Size(376, 43);
            PasswordTxtBox.TabIndex = 3;
            // 
            // SubmitButton
            // 
            SubmitButton.BackColor = Color.Transparent;
            SubmitButton.CheckButton = false;
            SubmitButton.Checked = false;
            SubmitButton.CheckedBackground = Color.FromArgb(228, 228, 228);
            SubmitButton.CheckedImageTint = Color.White;
            SubmitButton.CheckedOutline = Color.FromArgb(228, 228, 228);
            SubmitButton.Content = "Submit";
            SubmitButton.DialogResult = DialogResult.None;
            SubmitButton.Font = new Font("Yu Gothic UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SubmitButton.ForeColor = Color.FromArgb(41, 41, 41);
            SubmitButton.HoverBackground = Color.FromArgb(228, 228, 228);
            SubmitButton.HoveredImageTint = Color.FromArgb(247, 247, 247);
            SubmitButton.HoverOutline = Color.Empty;
            SubmitButton.Image = null;
            SubmitButton.ImageAutoCenter = true;
            SubmitButton.ImageExpand = new Point(0, 0);
            SubmitButton.ImageOffset = new Point(0, 0);
            SubmitButton.ImageTint = Color.White;
            SubmitButton.Location = new Point(116, 385);
            SubmitButton.Name = "SubmitButton";
            SubmitButton.NormalBackground = Color.FromArgb(247, 247, 247);
            SubmitButton.NormalOutline = Color.Empty;
            SubmitButton.OutlineThickness = 1.6F;
            SubmitButton.PressedBackground = Color.Silver;
            SubmitButton.PressedImageTint = Color.FromArgb(228, 228, 228);
            SubmitButton.PressedOutline = Color.Empty;
            SubmitButton.Rounding = new Padding(25);
            SubmitButton.Size = new Size(313, 74);
            SubmitButton.TabIndex = 4;
            SubmitButton.TextOffset = new Point(0, 0);
            SubmitButton.Click += SubmitButton_Click;
            // 
            // cuiSeparator1
            // 
            cuiSeparator1.BackColor = Color.Transparent;
            cuiSeparator1.ForeColor = Color.FromArgb(247, 247, 247);
            cuiSeparator1.Location = new Point(61, 320);
            cuiSeparator1.Margin = new Padding(4, 3, 4, 3);
            cuiSeparator1.Name = "cuiSeparator1";
            cuiSeparator1.SeparatorMargin = 8;
            cuiSeparator1.Size = new Size(425, 47);
            cuiSeparator1.TabIndex = 5;
            cuiSeparator1.Thickness = 1F;
            cuiSeparator1.Vertical = false;
            // 
            // cuiBorder5
            // 
            cuiBorder5.BackColor = Color.Transparent;
            cuiBorder5.Controls.Add(LoginTxtBox);
            cuiBorder5.Location = new Point(61, 134);
            cuiBorder5.Name = "cuiBorder5";
            cuiBorder5.OutlineThickness = 1F;
            cuiBorder5.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder5.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder5.Rounding = new Padding(15);
            cuiBorder5.Size = new Size(425, 51);
            cuiBorder5.TabIndex = 6;
            // 
            // cuiBorder1
            // 
            cuiBorder1.BackColor = Color.Transparent;
            cuiBorder1.Controls.Add(PasswordTxtBox);
            cuiBorder1.Location = new Point(61, 213);
            cuiBorder1.Name = "cuiBorder1";
            cuiBorder1.OutlineThickness = 1F;
            cuiBorder1.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder1.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder1.Rounding = new Padding(15);
            cuiBorder1.Size = new Size(425, 51);
            cuiBorder1.TabIndex = 7;
            // 
            // cuiBorder2
            // 
            cuiBorder2.Controls.Add(pictureBox1);
            cuiBorder2.Controls.Add(cuiBorder5);
            cuiBorder2.Controls.Add(cuiBorder1);
            cuiBorder2.Controls.Add(SubmitButton);
            cuiBorder2.Controls.Add(cuiSeparator1);
            cuiBorder2.Location = new Point(499, 3);
            cuiBorder2.Name = "cuiBorder2";
            cuiBorder2.OutlineThickness = 1F;
            cuiBorder2.PanelColor = Color.FromArgb(41, 41, 41);
            cuiBorder2.PanelOutlineColor = Color.FromArgb(41, 41, 41);
            cuiBorder2.Rounding = new Padding(0, 25, 25, 0);
            cuiBorder2.Size = new Size(514, 493);
            cuiBorder2.TabIndex = 7;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.Снимок_экрана_2024_10_16_091718_removebg_preview;
            pictureBox1.Location = new Point(158, 7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(207, 121);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(228, 228, 228);
            ClientSize = new Size(1013, 494);
            Controls.Add(cuiBorder2);
            Controls.Add(PictureBox);
            Name = "LoginForm";
            Text = "Clothing Paradox";
            cuiBorder5.ResumeLayout(false);
            cuiBorder5.PerformLayout();
            cuiBorder1.ResumeLayout(false);
            cuiBorder1.PerformLayout();
            cuiBorder2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private CuoreUI.Controls.cuiPictureBox PictureBox;
        private TextBox LoginTxtBox;
        private TextBox PasswordTxtBox;
        private CuoreUI.Controls.cuiButton SubmitButton;
        private CuoreUI.Controls.cuiSeparator cuiSeparator1;
        private CuoreUI.Controls.cuiBorder cuiBorder5;
        private CuoreUI.Controls.cuiBorder cuiBorder1;
        private CuoreUI.Controls.cuiBorder cuiBorder2;
        private PictureBox pictureBox1;
    }
}
