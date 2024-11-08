namespace Desktop_App.Users
{
    partial class UserUC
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
            NameLabel = new CuoreUI.Controls.cuiLabel();
            AddressLabel = new CuoreUI.Controls.cuiLabel();
            RoleLabel = new CuoreUI.Controls.cuiLabel();
            cuiBorder1 = new CuoreUI.Controls.cuiBorder();
            PhoneNumberLabel = new CuoreUI.Controls.cuiLabel();
            InfoButton = new CuoreUI.Controls.cuiPictureBox();
            cuiSeparator1 = new CuoreUI.Controls.cuiSeparator();
            cuiBorder1.SuspendLayout();
            SuspendLayout();
            // 
            // NameLabel
            // 
            NameLabel.BackColor = Color.Transparent;
            NameLabel.Content = "Andrii\\ Matviienko";
            NameLabel.Font = new Font("Segoe UI", 18F);
            NameLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            NameLabel.Location = new Point(14, 20);
            NameLabel.Margin = new Padding(4, 3, 4, 3);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(203, 38);
            NameLabel.TabIndex = 0;
            // 
            // AddressLabel
            // 
            AddressLabel.BackColor = Color.Transparent;
            AddressLabel.Content = "`t\\ college\\ 13";
            AddressLabel.Font = new Font("Segoe UI", 18F);
            AddressLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            AddressLabel.Location = new Point(411, 20);
            AddressLabel.Margin = new Padding(4, 3, 4, 3);
            AddressLabel.Name = "AddressLabel";
            AddressLabel.Size = new Size(185, 38);
            AddressLabel.TabIndex = 1;
            // 
            // RoleLabel
            // 
            RoleLabel.BackColor = Color.Transparent;
            RoleLabel.Content = "Sales\\ Manager";
            RoleLabel.Font = new Font("Segoe UI", 18F);
            RoleLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            RoleLabel.Location = new Point(591, 20);
            RoleLabel.Margin = new Padding(4, 3, 4, 3);
            RoleLabel.Name = "RoleLabel";
            RoleLabel.Size = new Size(170, 38);
            RoleLabel.TabIndex = 2;
            // 
            // cuiBorder1
            // 
            cuiBorder1.Controls.Add(PhoneNumberLabel);
            cuiBorder1.Controls.Add(InfoButton);
            cuiBorder1.Controls.Add(cuiSeparator1);
            cuiBorder1.Controls.Add(NameLabel);
            cuiBorder1.Controls.Add(AddressLabel);
            cuiBorder1.Controls.Add(RoleLabel);
            cuiBorder1.Dock = DockStyle.Fill;
            cuiBorder1.Location = new Point(0, 0);
            cuiBorder1.Name = "cuiBorder1";
            cuiBorder1.OutlineThickness = 1F;
            cuiBorder1.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder1.PanelOutlineColor = Color.White;
            cuiBorder1.Rounding = new Padding(15);
            cuiBorder1.Size = new Size(858, 76);
            cuiBorder1.TabIndex = 5;
            // 
            // PhoneNumberLabel
            // 
            PhoneNumberLabel.BackColor = Color.Transparent;
            PhoneNumberLabel.Content = "\\+31687224488";
            PhoneNumberLabel.Font = new Font("Segoe UI", 18F);
            PhoneNumberLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Left;
            PhoneNumberLabel.Location = new Point(225, 20);
            PhoneNumberLabel.Margin = new Padding(4, 3, 4, 3);
            PhoneNumberLabel.Name = "PhoneNumberLabel";
            PhoneNumberLabel.Size = new Size(178, 38);
            PhoneNumberLabel.TabIndex = 7;
            // 
            // InfoButton
            // 
            InfoButton.BackColor = Color.Transparent;
            InfoButton.BackgroundImage = Properties.Resources.icons8_more_info_96;
            InfoButton.BackgroundImageLayout = ImageLayout.Center;
            InfoButton.Content = null;
            InfoButton.CornerRadius = 8;
            InfoButton.ImageTint = Color.White;
            InfoButton.Location = new Point(756, 3);
            InfoButton.Margin = new Padding(4, 3, 4, 3);
            InfoButton.Name = "InfoButton";
            InfoButton.Size = new Size(102, 64);
            InfoButton.TabIndex = 6;
            InfoButton.Click += InfoButton_Click;
            // 
            // cuiSeparator1
            // 
            cuiSeparator1.BackColor = Color.Transparent;
            cuiSeparator1.ForeColor = Color.FromArgb(34, 34, 34);
            cuiSeparator1.Location = new Point(0, 64);
            cuiSeparator1.Margin = new Padding(4, 3, 4, 3);
            cuiSeparator1.Name = "cuiSeparator1";
            cuiSeparator1.SeparatorMargin = 8;
            cuiSeparator1.Size = new Size(862, 12);
            cuiSeparator1.TabIndex = 5;
            cuiSeparator1.Thickness = 1F;
            cuiSeparator1.Vertical = false;
            // 
            // UserUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 232, 232);
            Controls.Add(cuiBorder1);
            Name = "UserUC";
            Size = new Size(858, 76);
            cuiBorder1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiLabel NameLabel;
        private CuoreUI.Controls.cuiLabel AddressLabel;
        private CuoreUI.Controls.cuiLabel RoleLabel;
        private CuoreUI.Controls.cuiBorder cuiBorder1;
        private CuoreUI.Controls.cuiSeparator cuiSeparator1;
        private CuoreUI.Controls.cuiPictureBox InfoButton;
        private CuoreUI.Controls.cuiLabel PhoneNumberLabel;
    }
}
