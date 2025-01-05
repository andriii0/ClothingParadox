namespace Desktop_App
{
    partial class MainPage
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
            WholeSideBarPanel = new Panel();
            panel1 = new Panel();
            LogOutBtn = new Button();
            DashboardBtn = new Button();
            BtnProducts = new Button();
            PnlNav = new Panel();
            BtnUsers = new Button();
            ProfilePanel = new Panel();
            pictureBox1 = new PictureBox();
            WelcomeLbl = new Label();
            MinimizeBtn = new Button();
            BtnClose = new Button();
            BtnMaximize = new Button();
            MainPanel = new CuoreUI.Controls.cuiBorder();
            TopBarPanel = new CuoreUI.Controls.cuiBorder();
            TagsBtn = new Button();
            WholeSideBarPanel.SuspendLayout();
            panel1.SuspendLayout();
            ProfilePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            TopBarPanel.SuspendLayout();
            SuspendLayout();
            // 
            // WholeSideBarPanel
            // 
            WholeSideBarPanel.BackColor = Color.FromArgb(41, 41, 41);
            WholeSideBarPanel.Controls.Add(TagsBtn);
            WholeSideBarPanel.Controls.Add(panel1);
            WholeSideBarPanel.Controls.Add(DashboardBtn);
            WholeSideBarPanel.Controls.Add(BtnProducts);
            WholeSideBarPanel.Controls.Add(PnlNav);
            WholeSideBarPanel.Controls.Add(BtnUsers);
            WholeSideBarPanel.Controls.Add(ProfilePanel);
            WholeSideBarPanel.Dock = DockStyle.Left;
            WholeSideBarPanel.Location = new Point(0, 0);
            WholeSideBarPanel.Name = "WholeSideBarPanel";
            WholeSideBarPanel.Size = new Size(200, 769);
            WholeSideBarPanel.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(LogOutBtn);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 712);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 57);
            panel1.TabIndex = 11;
            // 
            // LogOutBtn
            // 
            LogOutBtn.Dock = DockStyle.Top;
            LogOutBtn.FlatAppearance.BorderSize = 0;
            LogOutBtn.FlatStyle = FlatStyle.Flat;
            LogOutBtn.Font = new Font("Century Gothic", 12F);
            LogOutBtn.ForeColor = Color.White;
            LogOutBtn.Image = Properties.Resources.icons8_logout_50;
            LogOutBtn.Location = new Point(0, 0);
            LogOutBtn.Name = "LogOutBtn";
            LogOutBtn.Size = new Size(200, 54);
            LogOutBtn.TabIndex = 11;
            LogOutBtn.Text = "Log out";
            LogOutBtn.TextAlign = ContentAlignment.MiddleLeft;
            LogOutBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            LogOutBtn.UseVisualStyleBackColor = true;
            LogOutBtn.Click += LogOutBtn_Click;
            // 
            // DashboardBtn
            // 
            DashboardBtn.Dock = DockStyle.Top;
            DashboardBtn.FlatAppearance.BorderSize = 0;
            DashboardBtn.FlatStyle = FlatStyle.Flat;
            DashboardBtn.Font = new Font("Century Gothic", 12F);
            DashboardBtn.ForeColor = Color.White;
            DashboardBtn.Image = Properties.Resources.icons8_dashboard_layout_48__1_;
            DashboardBtn.Location = new Point(0, 294);
            DashboardBtn.Name = "DashboardBtn";
            DashboardBtn.Size = new Size(200, 57);
            DashboardBtn.TabIndex = 10;
            DashboardBtn.Text = "Dashboard";
            DashboardBtn.TextAlign = ContentAlignment.MiddleLeft;
            DashboardBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            DashboardBtn.UseVisualStyleBackColor = true;
            DashboardBtn.Click += DashboardBtn_Click;
            // 
            // BtnProducts
            // 
            BtnProducts.Dock = DockStyle.Top;
            BtnProducts.FlatAppearance.BorderSize = 0;
            BtnProducts.FlatStyle = FlatStyle.Flat;
            BtnProducts.Font = new Font("Century Gothic", 12F);
            BtnProducts.ForeColor = Color.White;
            BtnProducts.Image = Properties.Resources.icons8_product_50;
            BtnProducts.Location = new Point(0, 234);
            BtnProducts.Name = "BtnProducts";
            BtnProducts.Size = new Size(200, 60);
            BtnProducts.TabIndex = 9;
            BtnProducts.Text = "Products";
            BtnProducts.TextAlign = ContentAlignment.MiddleLeft;
            BtnProducts.TextImageRelation = TextImageRelation.ImageBeforeText;
            BtnProducts.UseVisualStyleBackColor = true;
            BtnProducts.Click += BtnProducts_Click;
            // 
            // PnlNav
            // 
            PnlNav.Location = new Point(0, 257);
            PnlNav.Name = "PnlNav";
            PnlNav.Size = new Size(3, 133);
            PnlNav.TabIndex = 0;
            // 
            // BtnUsers
            // 
            BtnUsers.Dock = DockStyle.Top;
            BtnUsers.FlatAppearance.BorderSize = 0;
            BtnUsers.FlatStyle = FlatStyle.Flat;
            BtnUsers.Font = new Font("Century Gothic", 12F);
            BtnUsers.ForeColor = Color.White;
            BtnUsers.Image = Properties.Resources.icons8_employee_50__1_;
            BtnUsers.Location = new Point(0, 178);
            BtnUsers.Name = "BtnUsers";
            BtnUsers.Size = new Size(200, 56);
            BtnUsers.TabIndex = 8;
            BtnUsers.Text = "Users";
            BtnUsers.TextAlign = ContentAlignment.MiddleLeft;
            BtnUsers.TextImageRelation = TextImageRelation.ImageBeforeText;
            BtnUsers.UseVisualStyleBackColor = true;
            BtnUsers.Click += BtnUsers_Click;
            // 
            // ProfilePanel
            // 
            ProfilePanel.BackColor = Color.FromArgb(41, 41, 41);
            ProfilePanel.Controls.Add(pictureBox1);
            ProfilePanel.Controls.Add(WelcomeLbl);
            ProfilePanel.Dock = DockStyle.Top;
            ProfilePanel.Location = new Point(0, 0);
            ProfilePanel.Name = "ProfilePanel";
            ProfilePanel.Size = new Size(200, 178);
            ProfilePanel.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Снимок_экрана_2024_10_16_091718_removebg_preview;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(207, 126);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // WelcomeLbl
            // 
            WelcomeLbl.AutoSize = true;
            WelcomeLbl.ForeColor = Color.Snow;
            WelcomeLbl.Location = new Point(45, 141);
            WelcomeLbl.Name = "WelcomeLbl";
            WelcomeLbl.Size = new Size(95, 17);
            WelcomeLbl.TabIndex = 1;
            WelcomeLbl.Text = "Welcome User";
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
            MinimizeBtn.Location = new Point(768, 4);
            MinimizeBtn.Margin = new Padding(3, 4, 3, 4);
            MinimizeBtn.Name = "MinimizeBtn";
            MinimizeBtn.Size = new Size(42, 33);
            MinimizeBtn.TabIndex = 0;
            MinimizeBtn.Text = "_";
            MinimizeBtn.UseVisualStyleBackColor = false;
            MinimizeBtn.Click += MinimizeBtn_Click;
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
            BtnClose.Location = new Point(864, 4);
            BtnClose.Margin = new Padding(3, 4, 3, 4);
            BtnClose.Name = "BtnClose";
            BtnClose.Size = new Size(42, 33);
            BtnClose.TabIndex = 2;
            BtnClose.Text = "X";
            BtnClose.UseVisualStyleBackColor = false;
            BtnClose.Click += BtnClose_Click;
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
            BtnMaximize.Location = new Point(816, 4);
            BtnMaximize.Margin = new Padding(3, 4, 3, 4);
            BtnMaximize.Name = "BtnMaximize";
            BtnMaximize.Size = new Size(42, 33);
            BtnMaximize.TabIndex = 1;
            BtnMaximize.Text = "🗖";
            BtnMaximize.UseVisualStyleBackColor = false;
            BtnMaximize.Click += BtnMaximize_Click;
            // 
            // MainPanel
            // 
            MainPanel.BackColor = Color.FromArgb(41, 41, 41);
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(200, 0);
            MainPanel.Name = "MainPanel";
            MainPanel.OutlineThickness = 1F;
            MainPanel.PanelColor = Color.FromArgb(228, 228, 228);
            MainPanel.PanelOutlineColor = Color.FromArgb(228, 228, 228);
            MainPanel.Rounding = new Padding(0, 0, 15, 0);
            MainPanel.Size = new Size(913, 769);
            MainPanel.TabIndex = 2;
            // 
            // TopBarPanel
            // 
            TopBarPanel.BackColor = Color.FromArgb(41, 41, 41);
            TopBarPanel.Controls.Add(BtnClose);
            TopBarPanel.Controls.Add(MinimizeBtn);
            TopBarPanel.Controls.Add(BtnMaximize);
            TopBarPanel.Dock = DockStyle.Top;
            TopBarPanel.Location = new Point(200, 0);
            TopBarPanel.Name = "TopBarPanel";
            TopBarPanel.OutlineThickness = 1F;
            TopBarPanel.PanelColor = Color.FromArgb(228, 228, 228);
            TopBarPanel.PanelOutlineColor = Color.FromArgb(228, 228, 228);
            TopBarPanel.Rounding = new Padding(0, 15, 0, 0);
            TopBarPanel.Size = new Size(913, 45);
            TopBarPanel.TabIndex = 2;
            TopBarPanel.MouseDown += TopBarPanel_MouseDown;
            TopBarPanel.MouseMove += TopBarPanel_MouseMove;
            // 
            // TagsBtn
            // 
            TagsBtn.Dock = DockStyle.Top;
            TagsBtn.FlatAppearance.BorderSize = 0;
            TagsBtn.FlatStyle = FlatStyle.Flat;
            TagsBtn.Font = new Font("Century Gothic", 12F);
            TagsBtn.ForeColor = Color.White;
            TagsBtn.Image = Properties.Resources.icons8_tag_50;
            TagsBtn.Location = new Point(0, 351);
            TagsBtn.Name = "TagsBtn";
            TagsBtn.Size = new Size(200, 57);
            TagsBtn.TabIndex = 12;
            TagsBtn.Text = "Tags";
            TagsBtn.TextAlign = ContentAlignment.MiddleLeft;
            TagsBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            TagsBtn.UseVisualStyleBackColor = true;
            TagsBtn.Click += TagsBtn_Click;
            // 
            // MainPage
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(41, 41, 41);
            ClientSize = new Size(1113, 769);
            Controls.Add(TopBarPanel);
            Controls.Add(MainPanel);
            Controls.Add(WholeSideBarPanel);
            Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MainPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainPage";
            Load += MainPage_Load;
            Resize += MainPage_Resize;
            WholeSideBarPanel.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ProfilePanel.ResumeLayout(false);
            ProfilePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            TopBarPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel WholeSideBarPanel;
        private Panel ProfilePanel;
        private Button BtnUsers;
        private Panel PnlNav;
        private Label WelcomeLbl;
        private Button MinimizeBtn;
        private Button BtnClose;
        private Button BtnMaximize;
        private PictureBox pictureBox1;
        private Button BtnProducts;
        private CuoreUI.Controls.cuiBorder MainPanel;
        private CuoreUI.Controls.cuiBorder TopBarPanel;
        private Button DashboardBtn;
        private Panel panel1;
        private Button LogOutBtn;
        private Button TagsBtn;
    }
}