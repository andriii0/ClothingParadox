namespace Desktop_App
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
            flowLayoutPanel = new FlowLayoutPanel();
            NameLabel = new CuoreUI.Controls.cuiLabel();
            PhoneNumberLabel = new CuoreUI.Controls.cuiLabel();
            RoleLabel = new CuoreUI.Controls.cuiLabel();
            AddressLabel = new CuoreUI.Controls.cuiLabel();
            SuspendLayout();
            // 
            // flowLayoutPanel
            // 
            flowLayoutPanel.Location = new Point(1, 130);
            flowLayoutPanel.Name = "flowLayoutPanel";
            flowLayoutPanel.Size = new Size(871, 498);
            flowLayoutPanel.TabIndex = 0;
            // 
            // NameLabel
            // 
            NameLabel.Content = "Name";
            NameLabel.Font = new Font("Segoe UI", 18F);
            NameLabel.ForeColor = Color.White;
            NameLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center;
            NameLabel.Location = new Point(1, 86);
            NameLabel.Margin = new Padding(4, 3, 4, 3);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new Size(179, 38);
            NameLabel.TabIndex = 1;
            // 
            // PhoneNumberLabel
            // 
            PhoneNumberLabel.Content = "PhoneNumber";
            PhoneNumberLabel.Font = new Font("Segoe UI", 18F);
            PhoneNumberLabel.ForeColor = Color.White;
            PhoneNumberLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center;
            PhoneNumberLabel.Location = new Point(188, 86);
            PhoneNumberLabel.Margin = new Padding(4, 3, 4, 3);
            PhoneNumberLabel.Name = "PhoneNumberLabel";
            PhoneNumberLabel.Size = new Size(179, 38);
            PhoneNumberLabel.TabIndex = 6;
            // 
            // RoleLabel
            // 
            RoleLabel.Content = "Role";
            RoleLabel.Font = new Font("Segoe UI", 18F);
            RoleLabel.ForeColor = Color.White;
            RoleLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center;
            RoleLabel.Location = new Point(618, 86);
            RoleLabel.Margin = new Padding(4, 3, 4, 3);
            RoleLabel.Name = "RoleLabel";
            RoleLabel.Size = new Size(179, 38);
            RoleLabel.TabIndex = 5;
            // 
            // AddressLabel
            // 
            AddressLabel.Content = "Address";
            AddressLabel.Font = new Font("Segoe UI", 18F);
            AddressLabel.ForeColor = Color.White;
            AddressLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center;
            AddressLabel.Location = new Point(456, 86);
            AddressLabel.Margin = new Padding(4, 3, 4, 3);
            AddressLabel.Name = "AddressLabel";
            AddressLabel.Size = new Size(179, 38);
            AddressLabel.TabIndex = 4;
            // 
            // UsersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(68, 64, 84);
            ClientSize = new Size(874, 669);
            Controls.Add(PhoneNumberLabel);
            Controls.Add(RoleLabel);
            Controls.Add(AddressLabel);
            Controls.Add(NameLabel);
            Controls.Add(flowLayoutPanel);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "UsersForm";
            Text = "Employees";
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel;
        private CuoreUI.Controls.cuiLabel NameLabel;
        private CuoreUI.Controls.cuiLabel PhoneNumberLabel;
        private CuoreUI.Controls.cuiLabel RoleLabel;
        private CuoreUI.Controls.cuiLabel AddressLabel;
    }
}