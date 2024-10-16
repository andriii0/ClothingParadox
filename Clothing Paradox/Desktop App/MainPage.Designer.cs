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
            components = new System.ComponentModel.Container();
            WholeSideBarPanel = new Panel();
            BtnProducts = new Button();
            PnlNav = new Panel();
            BtnUsers = new Button();
            ProfilePanel = new Panel();
            pictureBox1 = new PictureBox();
            WelcomeLbl = new Label();
            TimeLBL = new Label();
            TopBarPanel = new Panel();
            BtnClose = new Button();
            BtnMaximize = new Button();
            MinimizeBtn = new Button();
            MainPanel = new Panel();
            LiveTimeTimer = new System.Windows.Forms.Timer(components);
            WholeSideBarPanel.SuspendLayout();
            ProfilePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            TopBarPanel.SuspendLayout();
            SuspendLayout();
            // 
            // WholeSideBarPanel
            // 
            WholeSideBarPanel.BackColor = Color.FromArgb(47, 36, 58);
            WholeSideBarPanel.Controls.Add(BtnProducts);
            WholeSideBarPanel.Controls.Add(PnlNav);
            WholeSideBarPanel.Controls.Add(BtnUsers);
            WholeSideBarPanel.Controls.Add(ProfilePanel);
            WholeSideBarPanel.Dock = DockStyle.Left;
            WholeSideBarPanel.Location = new Point(0, 0);
            WholeSideBarPanel.Name = "WholeSideBarPanel";
            WholeSideBarPanel.Size = new Size(213, 769);
            WholeSideBarPanel.TabIndex = 0;
            // 
            // BtnProducts
            // 
            BtnProducts.Dock = DockStyle.Top;
            BtnProducts.FlatAppearance.BorderSize = 0;
            BtnProducts.FlatStyle = FlatStyle.Flat;
            BtnProducts.ForeColor = Color.White;
            BtnProducts.Image = Properties.Resources.icons8_product_50;
            BtnProducts.Location = new Point(0, 223);
            BtnProducts.Name = "BtnProducts";
            BtnProducts.Size = new Size(213, 45);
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
            BtnUsers.ForeColor = Color.White;
            BtnUsers.Image = Properties.Resources.icons8_employee_50__1_;
            BtnUsers.Location = new Point(0, 178);
            BtnUsers.Name = "BtnUsers";
            BtnUsers.Size = new Size(213, 45);
            BtnUsers.TabIndex = 8;
            BtnUsers.Text = "Employees";
            BtnUsers.TextAlign = ContentAlignment.MiddleLeft;
            BtnUsers.TextImageRelation = TextImageRelation.ImageBeforeText;
            BtnUsers.UseVisualStyleBackColor = true;
            BtnUsers.Click += BtnEmployees_Click_1;
            // 
            // ProfilePanel
            // 
            ProfilePanel.BackColor = Color.FromArgb(47, 36, 58);
            ProfilePanel.Controls.Add(pictureBox1);
            ProfilePanel.Controls.Add(WelcomeLbl);
            ProfilePanel.Dock = DockStyle.Top;
            ProfilePanel.Location = new Point(0, 0);
            ProfilePanel.Name = "ProfilePanel";
            ProfilePanel.Size = new Size(213, 178);
            ProfilePanel.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Снимок_экрана_2024_10_16_091718_removebg_preview;
            pictureBox1.Location = new Point(3, 3);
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
            WelcomeLbl.Location = new Point(47, 132);
            WelcomeLbl.Name = "WelcomeLbl";
            WelcomeLbl.Size = new Size(95, 17);
            WelcomeLbl.TabIndex = 1;
            WelcomeLbl.Text = "Welcome User";
            // 
            // TimeLBL
            // 
            TimeLBL.AutoSize = true;
            TimeLBL.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TimeLBL.ForeColor = Color.White;
            TimeLBL.Location = new Point(19, 36);
            TimeLBL.Name = "TimeLBL";
            TimeLBL.Size = new Size(71, 19);
            TimeLBL.TabIndex = 3;
            TimeLBL.Text = "00:00:00";
            // 
            // TopBarPanel
            // 
            TopBarPanel.BackColor = Color.FromArgb(47, 36, 58);
            TopBarPanel.Controls.Add(TimeLBL);
            TopBarPanel.Controls.Add(BtnClose);
            TopBarPanel.Controls.Add(BtnMaximize);
            TopBarPanel.Controls.Add(MinimizeBtn);
            TopBarPanel.Dock = DockStyle.Top;
            TopBarPanel.Location = new Point(213, 0);
            TopBarPanel.Name = "TopBarPanel";
            TopBarPanel.Size = new Size(900, 100);
            TopBarPanel.TabIndex = 1;
            TopBarPanel.MouseDown += TopBarPanel_MouseDown;
            TopBarPanel.MouseMove += TopBarPanel_MouseMove;
            // 
            // BtnClose
            // 
            BtnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BtnClose.FlatAppearance.BorderSize = 0;
            BtnClose.FlatStyle = FlatStyle.Flat;
            BtnClose.ForeColor = Color.White;
            BtnClose.Location = new Point(830, 8);
            BtnClose.Margin = new Padding(3, 4, 3, 4);
            BtnClose.Name = "BtnClose";
            BtnClose.Size = new Size(42, 33);
            BtnClose.TabIndex = 2;
            BtnClose.Text = "X";
            BtnClose.UseVisualStyleBackColor = true;
            BtnClose.Click += BtnClose_Click;
            // 
            // BtnMaximize
            // 
            BtnMaximize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnMaximize.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BtnMaximize.FlatAppearance.BorderSize = 0;
            BtnMaximize.FlatStyle = FlatStyle.Flat;
            BtnMaximize.ForeColor = Color.White;
            BtnMaximize.Location = new Point(784, 8);
            BtnMaximize.Margin = new Padding(3, 4, 3, 4);
            BtnMaximize.Name = "BtnMaximize";
            BtnMaximize.Size = new Size(42, 33);
            BtnMaximize.TabIndex = 1;
            BtnMaximize.Text = "🗖";
            BtnMaximize.UseVisualStyleBackColor = true;
            BtnMaximize.Click += BtnMaximize_Click;
            // 
            // MinimizeBtn
            // 
            MinimizeBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            MinimizeBtn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            MinimizeBtn.FlatAppearance.BorderSize = 0;
            MinimizeBtn.FlatStyle = FlatStyle.Flat;
            MinimizeBtn.ForeColor = Color.White;
            MinimizeBtn.Location = new Point(735, 4);
            MinimizeBtn.Margin = new Padding(3, 4, 3, 4);
            MinimizeBtn.Name = "MinimizeBtn";
            MinimizeBtn.Size = new Size(42, 33);
            MinimizeBtn.TabIndex = 0;
            MinimizeBtn.Text = "_";
            MinimizeBtn.UseVisualStyleBackColor = true;
            MinimizeBtn.Click += MinimizeBtn_Click;
            // 
            // MainPanel
            // 
            MainPanel.BackColor = Color.FromArgb(68, 64, 84);
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(213, 100);
            MainPanel.Name = "MainPanel";
            MainPanel.Size = new Size(900, 669);
            MainPanel.TabIndex = 2;
            // 
            // LiveTimeTimer
            // 
            LiveTimeTimer.Tick += LiveTimeTimer_Tick;
            // 
            // MainPage
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1113, 769);
            Controls.Add(MainPanel);
            Controls.Add(TopBarPanel);
            Controls.Add(WholeSideBarPanel);
            Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MainPage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainPage";
            FormClosed += MainPage_FormClosed;
            Load += MainPage_Load;
            WholeSideBarPanel.ResumeLayout(false);
            ProfilePanel.ResumeLayout(false);
            ProfilePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            TopBarPanel.ResumeLayout(false);
            TopBarPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel WholeSideBarPanel;
        private Panel ProfilePanel;
        private Panel TopBarPanel;
        private Panel MainPanel;
        private Button BtnUsers;
        private Panel PnlNav;
        private Label WelcomeLbl;
        private Button MinimizeBtn;
        private Button BtnClose;
        private Button BtnMaximize;
        private Label TimeLBL;
        private System.Windows.Forms.Timer LiveTimeTimer;
        private PictureBox pictureBox1;
        private Button BtnProducts;
    }
}