namespace Desktop_App.Users
{
    partial class UsersForm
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
            NameLabel = new CuoreUI.Controls.cuiLabel();
            PhoneNumberLabel = new CuoreUI.Controls.cuiLabel();
            RoleLabel = new CuoreUI.Controls.cuiLabel();
            AddressLabel = new CuoreUI.Controls.cuiLabel();
            UsersPanel = new CuoreUI.Controls.cuiBorder();
            NothingFoundLbl = new CuoreUI.Controls.cuiLabel();
            cuiBorder1 = new CuoreUI.Controls.cuiBorder();
            SearchTxtBox = new TextBox();
            cuiBorder2 = new CuoreUI.Controls.cuiBorder();
            SearchBtn = new CuoreUI.Controls.cuiPictureBox();
            cuiBorder3 = new CuoreUI.Controls.cuiBorder();
            AddUsersBtn = new CuoreUI.Controls.cuiPictureBox();
            cuiBorder1.SuspendLayout();
            cuiBorder2.SuspendLayout();
            cuiBorder3.SuspendLayout();
            SuspendLayout();
            // 
            // NameLabel
            // 
            NameLabel.Content = "Name";
            NameLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            NameLabel.ForeColor = Color.Black;
            NameLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            NameLabel.Location = new Point(12, 126);
            NameLabel.Margin = new Padding(4, 3, 4, 3);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(179, 38);
            NameLabel.TabIndex = 1;
            // 
            // PhoneNumberLabel
            // 
            PhoneNumberLabel.Content = "PhoneNumber";
            PhoneNumberLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            PhoneNumberLabel.ForeColor = Color.Black;
            PhoneNumberLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            PhoneNumberLabel.Location = new Point(173, 126);
            PhoneNumberLabel.Margin = new Padding(4, 3, 4, 3);
            PhoneNumberLabel.Name = "PhoneNumberLabel";
            PhoneNumberLabel.Size = new Size(238, 38);
            PhoneNumberLabel.TabIndex = 6;
            // 
            // RoleLabel
            // 
            RoleLabel.Content = "Role";
            RoleLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            RoleLabel.ForeColor = Color.Black;
            RoleLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            RoleLabel.Location = new Point(616, 126);
            RoleLabel.Margin = new Padding(4, 3, 4, 3);
            RoleLabel.Name = "RoleLabel";
            RoleLabel.Size = new Size(179, 38);
            RoleLabel.TabIndex = 5;
            // 
            // AddressLabel
            // 
            AddressLabel.Content = "Address";
            AddressLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            AddressLabel.ForeColor = Color.Black;
            AddressLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            AddressLabel.Location = new Point(417, 126);
            AddressLabel.Margin = new Padding(4, 3, 4, 3);
            AddressLabel.Name = "AddressLabel";
            AddressLabel.Size = new Size(179, 38);
            AddressLabel.TabIndex = 4;
            // 
            // UsersPanel
            // 
            UsersPanel.Location = new Point(-4, 170);
            UsersPanel.Name = "UsersPanel";
            UsersPanel.OutlineThickness = 1F;
            UsersPanel.PanelColor = Color.FromArgb(228, 228, 228);
            UsersPanel.PanelOutlineColor = Color.FromArgb(228, 228, 228);
            UsersPanel.Rounding = new Padding(8);
            UsersPanel.Size = new Size(914, 498);
            UsersPanel.TabIndex = 7;
            // 
            // NothingFoundLbl
            // 
            NothingFoundLbl.BackColor = Color.Transparent;
            NothingFoundLbl.Content = "Unfortunately,\\ \\ nothing\\ meeting\\ your\\ search\\ was\\ found";
            NothingFoundLbl.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            NothingFoundLbl.ForeColor = Color.FromArgb(235, 87, 87);
            NothingFoundLbl.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            NothingFoundLbl.Location = new Point(12, 97);
            NothingFoundLbl.Margin = new Padding(4, 3, 4, 3);
            NothingFoundLbl.Name = "NothingFoundLbl";
            NothingFoundLbl.Size = new Size(604, 31);
            NothingFoundLbl.TabIndex = 10;
            NothingFoundLbl.Visible = false;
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
            cuiBorder1.TabIndex = 8;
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
            cuiBorder2.TabIndex = 9;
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
            // cuiBorder3
            // 
            cuiBorder3.Controls.Add(AddUsersBtn);
            cuiBorder3.Location = new Point(809, 51);
            cuiBorder3.Name = "cuiBorder3";
            cuiBorder3.OutlineThickness = 1F;
            cuiBorder3.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder3.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder3.Rounding = new Padding(15);
            cuiBorder3.Size = new Size(47, 40);
            cuiBorder3.TabIndex = 10;
            // 
            // AddUsersBtn
            // 
            AddUsersBtn.BackColor = Color.Transparent;
            AddUsersBtn.BackgroundImage = Properties.Resources.icons8_плюс_30;
            AddUsersBtn.BackgroundImageLayout = ImageLayout.Center;
            AddUsersBtn.Content = null;
            AddUsersBtn.CornerRadius = 8;
            AddUsersBtn.ImageTint = Color.White;
            AddUsersBtn.Location = new Point(4, 3);
            AddUsersBtn.Margin = new Padding(4, 3, 4, 3);
            AddUsersBtn.Name = "AddUsersBtn";
            AddUsersBtn.Size = new Size(39, 34);
            AddUsersBtn.TabIndex = 0;
            AddUsersBtn.Click += AddUserBtn_Click;
            // 
            // UsersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(228, 228, 228);
            ClientSize = new Size(909, 667);
            Controls.Add(NothingFoundLbl);
            Controls.Add(cuiBorder3);
            Controls.Add(cuiBorder2);
            Controls.Add(cuiBorder1);
            Controls.Add(UsersPanel);
            Controls.Add(PhoneNumberLabel);
            Controls.Add(RoleLabel);
            Controls.Add(AddressLabel);
            Controls.Add(NameLabel);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "UsersForm";
            Text = "Employees";
            Load += UsersForm_Load;
            cuiBorder1.ResumeLayout(false);
            cuiBorder1.PerformLayout();
            cuiBorder2.ResumeLayout(false);
            cuiBorder3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private CuoreUI.Controls.cuiLabel NameLabel;
        private CuoreUI.Controls.cuiLabel PhoneNumberLabel;
        private CuoreUI.Controls.cuiLabel RoleLabel;
        private CuoreUI.Controls.cuiLabel AddressLabel;
        private CuoreUI.Controls.cuiBorder UsersPanel;
        private CuoreUI.Controls.cuiBorder cuiBorder1;
        private TextBox SearchTxtBox;
        private CuoreUI.Controls.cuiBorder cuiBorder2;
        private CuoreUI.Controls.cuiPictureBox SearchBtn;
        private CuoreUI.Controls.cuiBorder cuiBorder3;
        private CuoreUI.Controls.cuiPictureBox AddUsersBtn;
        private CuoreUI.Controls.cuiLabel NothingFoundLbl;
    }
}