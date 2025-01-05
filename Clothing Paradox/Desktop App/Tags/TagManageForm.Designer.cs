namespace Desktop_App.Tags
{
    partial class TagManageForm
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
            NameTxtBox = new TextBox();
            ApproveChangesBtn = new CuoreUI.Controls.cuiButton();
            IdLbl = new CuoreUI.Controls.cuiLabel();
            cuiBorder9 = new CuoreUI.Controls.cuiBorder();
            DeleteTagBtn = new CuoreUI.Controls.cuiPictureBox();
            cuiBorder5.SuspendLayout();
            cuiBorder9.SuspendLayout();
            SuspendLayout();
            // 
            // cuiBorder5
            // 
            cuiBorder5.Controls.Add(NameTxtBox);
            cuiBorder5.ForeColor = Color.FromArgb(60, 60, 60);
            cuiBorder5.Location = new Point(22, 65);
            cuiBorder5.Name = "cuiBorder5";
            cuiBorder5.OutlineThickness = 1F;
            cuiBorder5.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder5.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder5.Rounding = new Padding(15);
            cuiBorder5.Size = new Size(434, 43);
            cuiBorder5.TabIndex = 44;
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
            ApproveChangesBtn.Location = new Point(22, 145);
            ApproveChangesBtn.Name = "ApproveChangesBtn";
            ApproveChangesBtn.NormalBackground = Color.FromArgb(82, 183, 136);
            ApproveChangesBtn.NormalOutline = Color.Empty;
            ApproveChangesBtn.OutlineThickness = 1.6F;
            ApproveChangesBtn.PressedBackground = Color.FromArgb(52, 153, 106);
            ApproveChangesBtn.PressedImageTint = Color.White;
            ApproveChangesBtn.PressedOutline = Color.Empty;
            ApproveChangesBtn.Rounding = new Padding(8);
            ApproveChangesBtn.Size = new Size(432, 47);
            ApproveChangesBtn.TabIndex = 45;
            ApproveChangesBtn.TextOffset = new Point(0, 0);
            ApproveChangesBtn.Click += ApproveChangesBtn_Click;
            // 
            // IdLbl
            // 
            IdLbl.BackColor = Color.Transparent;
            IdLbl.Content = "Id:\\ ";
            IdLbl.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            IdLbl.ForeColor = Color.FromArgb(60, 60, 60);
            IdLbl.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            IdLbl.Location = new Point(22, 23);
            IdLbl.Margin = new Padding(4, 3, 4, 3);
            IdLbl.Name = "IdLbl";
            IdLbl.Size = new Size(190, 36);
            IdLbl.TabIndex = 46;
            // 
            // cuiBorder9
            // 
            cuiBorder9.Controls.Add(DeleteTagBtn);
            cuiBorder9.Location = new Point(426, 12);
            cuiBorder9.Name = "cuiBorder9";
            cuiBorder9.OutlineThickness = 1F;
            cuiBorder9.PanelColor = Color.FromArgb(235, 87, 87);
            cuiBorder9.PanelOutlineColor = Color.FromArgb(235, 87, 87);
            cuiBorder9.Rounding = new Padding(15);
            cuiBorder9.Size = new Size(48, 43);
            cuiBorder9.TabIndex = 47;
            // 
            // DeleteTagBtn
            // 
            DeleteTagBtn.BackColor = Color.Transparent;
            DeleteTagBtn.BackgroundImage = Properties.Resources.icons8_мусор_50;
            DeleteTagBtn.BackgroundImageLayout = ImageLayout.Stretch;
            DeleteTagBtn.Content = null;
            DeleteTagBtn.CornerRadius = 8;
            DeleteTagBtn.ImageTint = Color.White;
            DeleteTagBtn.Location = new Point(4, 3);
            DeleteTagBtn.Margin = new Padding(4, 3, 4, 3);
            DeleteTagBtn.Name = "DeleteTagBtn";
            DeleteTagBtn.Size = new Size(40, 37);
            DeleteTagBtn.TabIndex = 0;
            DeleteTagBtn.Click += DeleteTagBtn_Click;
            // 
            // TagManageForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(228, 228, 228);
            ClientSize = new Size(486, 214);
            Controls.Add(cuiBorder9);
            Controls.Add(IdLbl);
            Controls.Add(ApproveChangesBtn);
            Controls.Add(cuiBorder5);
            Name = "TagManageForm";
            Text = "TagManageForm";
            cuiBorder5.ResumeLayout(false);
            cuiBorder5.PerformLayout();
            cuiBorder9.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiBorder cuiBorder5;
        private TextBox NameTxtBox;
        private CuoreUI.Controls.cuiButton ApproveChangesBtn;
        private CuoreUI.Controls.cuiLabel IdLbl;
        private CuoreUI.Controls.cuiBorder cuiBorder9;
        private CuoreUI.Controls.cuiPictureBox DeleteTagBtn;
    }
}