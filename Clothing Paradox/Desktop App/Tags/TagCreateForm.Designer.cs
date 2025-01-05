namespace Desktop_App.Tags
{
    partial class TagCreateForm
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
            CreateTagBtn = new CuoreUI.Controls.cuiButton();
            cuiBorder5 = new CuoreUI.Controls.cuiBorder();
            NameTxtBox = new TextBox();
            cuiBorder5.SuspendLayout();
            SuspendLayout();
            // 
            // CreateTagBtn
            // 
            CreateTagBtn.CheckButton = false;
            CreateTagBtn.Checked = false;
            CreateTagBtn.CheckedBackground = Color.FromArgb(52, 153, 106);
            CreateTagBtn.CheckedImageTint = Color.White;
            CreateTagBtn.CheckedOutline = Color.FromArgb(52, 153, 106);
            CreateTagBtn.Content = "Create tag";
            CreateTagBtn.DialogResult = DialogResult.None;
            CreateTagBtn.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold);
            CreateTagBtn.ForeColor = Color.White;
            CreateTagBtn.HoverBackground = Color.FromArgb(82, 183, 136);
            CreateTagBtn.HoveredImageTint = Color.White;
            CreateTagBtn.HoverOutline = Color.Empty;
            CreateTagBtn.Image = Properties.Resources.icons8_checked_501;
            CreateTagBtn.ImageAutoCenter = true;
            CreateTagBtn.ImageExpand = new Point(0, 0);
            CreateTagBtn.ImageOffset = new Point(0, 0);
            CreateTagBtn.ImageTint = Color.White;
            CreateTagBtn.Location = new Point(26, 124);
            CreateTagBtn.Name = "CreateTagBtn";
            CreateTagBtn.NormalBackground = Color.FromArgb(82, 183, 136);
            CreateTagBtn.NormalOutline = Color.Empty;
            CreateTagBtn.OutlineThickness = 1.6F;
            CreateTagBtn.PressedBackground = Color.FromArgb(52, 153, 106);
            CreateTagBtn.PressedImageTint = Color.White;
            CreateTagBtn.PressedOutline = Color.Empty;
            CreateTagBtn.Rounding = new Padding(8);
            CreateTagBtn.Size = new Size(432, 47);
            CreateTagBtn.TabIndex = 47;
            CreateTagBtn.TextOffset = new Point(0, 0);
            CreateTagBtn.Click += CreateTagBtn_Click;
            // 
            // cuiBorder5
            // 
            cuiBorder5.Controls.Add(NameTxtBox);
            cuiBorder5.ForeColor = Color.FromArgb(60, 60, 60);
            cuiBorder5.Location = new Point(26, 44);
            cuiBorder5.Name = "cuiBorder5";
            cuiBorder5.OutlineThickness = 1F;
            cuiBorder5.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder5.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder5.Rounding = new Padding(15);
            cuiBorder5.Size = new Size(434, 43);
            cuiBorder5.TabIndex = 46;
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
            // TagCreateForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(228, 228, 228);
            ClientSize = new Size(486, 214);
            Controls.Add(CreateTagBtn);
            Controls.Add(cuiBorder5);
            Name = "TagCreateForm";
            Text = "TagCreateForm";
            cuiBorder5.ResumeLayout(false);
            cuiBorder5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiButton CreateTagBtn;
        private CuoreUI.Controls.cuiBorder cuiBorder5;
        private TextBox NameTxtBox;
    }
}