namespace Desktop_App.Templates
{
    partial class TagsForm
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
            TopBarPanel = new CuoreUI.Controls.cuiBorder();
            BtnClose = new Button();
            MinimizeBtn = new Button();
            BtnMaximize = new Button();
            TagsPanel = new CuoreUI.Controls.cuiBorder();
            cuiBorder3 = new CuoreUI.Controls.cuiBorder();
            AddUsersBtn = new CuoreUI.Controls.cuiPictureBox();
            TopBarPanel.SuspendLayout();
            cuiBorder3.SuspendLayout();
            SuspendLayout();
            // 
            // TopBarPanel
            // 
            TopBarPanel.BackColor = Color.FromArgb(41, 41, 41);
            TopBarPanel.Controls.Add(BtnClose);
            TopBarPanel.Controls.Add(MinimizeBtn);
            TopBarPanel.Controls.Add(BtnMaximize);
            TopBarPanel.Dock = DockStyle.Top;
            TopBarPanel.Location = new Point(0, 0);
            TopBarPanel.Name = "TopBarPanel";
            TopBarPanel.OutlineThickness = 1F;
            TopBarPanel.PanelColor = Color.FromArgb(228, 228, 228);
            TopBarPanel.PanelOutlineColor = Color.FromArgb(228, 228, 228);
            TopBarPanel.Rounding = new Padding(0, 15, 0, 0);
            TopBarPanel.Size = new Size(909, 45);
            TopBarPanel.TabIndex = 3;
            // 
            // BtnClose
            // 
            BtnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BtnClose.BackColor = Color.Transparent;
            BtnClose.FlatAppearance.BorderSize = 0;
            BtnClose.FlatStyle = FlatStyle.Flat;
            BtnClose.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            BtnClose.ForeColor = Color.Black;
            BtnClose.Location = new Point(1428, 4);
            BtnClose.Margin = new Padding(3, 4, 3, 4);
            BtnClose.Name = "BtnClose";
            BtnClose.Size = new Size(42, 33);
            BtnClose.TabIndex = 2;
            BtnClose.Text = "X";
            BtnClose.UseVisualStyleBackColor = false;
            // 
            // MinimizeBtn
            // 
            MinimizeBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            MinimizeBtn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            MinimizeBtn.BackColor = Color.Transparent;
            MinimizeBtn.FlatAppearance.BorderSize = 0;
            MinimizeBtn.FlatStyle = FlatStyle.Flat;
            MinimizeBtn.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            MinimizeBtn.ForeColor = Color.Black;
            MinimizeBtn.Location = new Point(1332, 4);
            MinimizeBtn.Margin = new Padding(3, 4, 3, 4);
            MinimizeBtn.Name = "MinimizeBtn";
            MinimizeBtn.Size = new Size(42, 33);
            MinimizeBtn.TabIndex = 0;
            MinimizeBtn.Text = "_";
            MinimizeBtn.UseVisualStyleBackColor = false;
            // 
            // BtnMaximize
            // 
            BtnMaximize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnMaximize.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BtnMaximize.BackColor = Color.Transparent;
            BtnMaximize.FlatAppearance.BorderSize = 0;
            BtnMaximize.FlatStyle = FlatStyle.Flat;
            BtnMaximize.Font = new Font("Century Gothic", 9F, FontStyle.Bold);
            BtnMaximize.ForeColor = Color.Black;
            BtnMaximize.Location = new Point(1380, 4);
            BtnMaximize.Margin = new Padding(3, 4, 3, 4);
            BtnMaximize.Name = "BtnMaximize";
            BtnMaximize.Size = new Size(42, 33);
            BtnMaximize.TabIndex = 1;
            BtnMaximize.Text = "🗖";
            BtnMaximize.UseVisualStyleBackColor = false;
            // 
            // TagsPanel
            // 
            TagsPanel.Location = new Point(0, 97);
            TagsPanel.Name = "TagsPanel";
            TagsPanel.OutlineThickness = 1F;
            TagsPanel.PanelColor = Color.FromArgb(228, 228, 228);
            TagsPanel.PanelOutlineColor = Color.FromArgb(228, 228, 228);
            TagsPanel.Rounding = new Padding(8);
            TagsPanel.Size = new Size(914, 569);
            TagsPanel.TabIndex = 8;
            // 
            // cuiBorder3
            // 
            cuiBorder3.Controls.Add(AddUsersBtn);
            cuiBorder3.Location = new Point(850, 51);
            cuiBorder3.Name = "cuiBorder3";
            cuiBorder3.OutlineThickness = 1F;
            cuiBorder3.PanelColor = Color.FromArgb(247, 247, 247);
            cuiBorder3.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            cuiBorder3.Rounding = new Padding(15);
            cuiBorder3.Size = new Size(47, 40);
            cuiBorder3.TabIndex = 11;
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
            AddUsersBtn.Click += AddUsersBtn_Click;
            // 
            // TagsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(228, 228, 228);
            ClientSize = new Size(909, 667);
            Controls.Add(cuiBorder3);
            Controls.Add(TagsPanel);
            Controls.Add(TopBarPanel);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "TagsForm";
            Text = "Employees";
            TopBarPanel.ResumeLayout(false);
            cuiBorder3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiBorder TopBarPanel;
        private Button BtnClose;
        private Button MinimizeBtn;
        private Button BtnMaximize;
        private CuoreUI.Controls.cuiBorder TagsPanel;
        private CuoreUI.Controls.cuiBorder cuiBorder3;
        private CuoreUI.Controls.cuiPictureBox AddUsersBtn;
    }
}