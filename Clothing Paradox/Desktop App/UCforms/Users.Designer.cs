namespace Desktop_App.UCforms
{
    partial class Users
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
            PhoneNumberLabel = new CuoreUI.Controls.cuiLabel();
            SuspendLayout();
            // 
            // NameLabel
            // 
            NameLabel.Content = "Name";
            NameLabel.Font = new Font("Segoe UI", 18F);
            NameLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center;
            NameLabel.Location = new Point(4, 20);
            NameLabel.Margin = new Padding(4, 3, 4, 3);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(179, 38);
            NameLabel.TabIndex = 0;
            // 
            // AddressLabel
            // 
            AddressLabel.Content = "Address";
            AddressLabel.Font = new Font("Segoe UI", 18F);
            AddressLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center;
            AddressLabel.Location = new Point(434, 20);
            AddressLabel.Margin = new Padding(4, 3, 4, 3);
            AddressLabel.Name = "AddressLabel";
            AddressLabel.Size = new Size(179, 38);
            AddressLabel.TabIndex = 1;
            // 
            // RoleLabel
            // 
            RoleLabel.Content = "Role";
            RoleLabel.Font = new Font("Segoe UI", 18F);
            RoleLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center;
            RoleLabel.Location = new Point(621, 20);
            RoleLabel.Margin = new Padding(4, 3, 4, 3);
            RoleLabel.Name = "RoleLabel";
            RoleLabel.Size = new Size(179, 38);
            RoleLabel.TabIndex = 2;
            // 
            // PhoneNumberLabel
            // 
            PhoneNumberLabel.Content = "PhoneNumber";
            PhoneNumberLabel.Font = new Font("Segoe UI", 18F);
            PhoneNumberLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center;
            PhoneNumberLabel.Location = new Point(191, 20);
            PhoneNumberLabel.Margin = new Padding(4, 3, 4, 3);
            PhoneNumberLabel.Name = "PhoneNumberLabel";
            PhoneNumberLabel.Size = new Size(179, 38);
            PhoneNumberLabel.TabIndex = 3;
            // 
            // Users
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(PhoneNumberLabel);
            Controls.Add(RoleLabel);
            Controls.Add(AddressLabel);
            Controls.Add(NameLabel);
            Name = "Users";
            Size = new Size(831, 76);
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiLabel NameLabel;
        private CuoreUI.Controls.cuiLabel AddressLabel;
        private CuoreUI.Controls.cuiLabel RoleLabel;
        private CuoreUI.Controls.cuiLabel PhoneNumberLabel;
    }
}
