namespace Desktop_App
{
    partial class EmployeeForm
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
            cuiTabControl1 = new CuoreUI.Controls.cuiTabControl();
            StockPage = new TabPage();
            UsersPage = new TabPage();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            cuiTabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // cuiTabControl1
            // 
            cuiTabControl1.AddButtonBackgroundColor = Color.White;
            cuiTabControl1.AllowNoTabs = false;
            cuiTabControl1.Appearance = TabAppearance.Buttons;
            cuiTabControl1.BackgroundColor = Color.FromArgb(10, 10, 10);
            cuiTabControl1.Controls.Add(StockPage);
            cuiTabControl1.Controls.Add(UsersPage);
            cuiTabControl1.DeletionColor = Color.White;
            cuiTabControl1.DeletionTabBackgroundColor = Color.Crimson;
            cuiTabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            cuiTabControl1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            cuiTabControl1.HoveredTabBackColor = Color.FromArgb(38, 38, 38);
            cuiTabControl1.HoveredTabTextBackColor = Color.FromArgb(92, 92, 92);
            cuiTabControl1.ItemSize = new Size(126, 42);
            cuiTabControl1.Location = new Point(-3, 1);
            cuiTabControl1.Name = "cuiTabControl1";
            cuiTabControl1.Rounding = 8;
            cuiTabControl1.SelectedIndex = 0;
            cuiTabControl1.SelectedTabBackColor = Color.Coral;
            cuiTabControl1.SelectedTabTextBackColor = Color.White;
            cuiTabControl1.Size = new Size(1019, 496);
            cuiTabControl1.SizeMode = TabSizeMode.FillToRight;
            cuiTabControl1.TabIndex = 0;
            cuiTabControl1.tabNamingConvention = "Users";
            cuiTabControl1.UnselectedTabBackColor = Color.FromArgb(24, 24, 24);
            cuiTabControl1.UnselectedTabTextBackColor = Color.FromArgb(64, 64, 64);
            // 
            // StockPage
            // 
            StockPage.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            StockPage.Location = new Point(4, 46);
            StockPage.Name = "StockPage";
            StockPage.Padding = new Padding(3);
            StockPage.Size = new Size(1011, 446);
            StockPage.TabIndex = 0;
            StockPage.Text = "Stock";
            StockPage.UseVisualStyleBackColor = true;
            // 
            // UsersPage
            // 
            UsersPage.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            UsersPage.Location = new Point(4, 46);
            UsersPage.Name = "UsersPage";
            UsersPage.Padding = new Padding(3);
            UsersPage.Size = new Size(1011, 446);
            UsersPage.TabIndex = 1;
            UsersPage.Text = "Users";
            UsersPage.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 46);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(634, 53);
            tabPage3.TabIndex = 0;
            tabPage3.Text = "tabPage3";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            tabPage4.Location = new Point(4, 46);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(192, 50);
            tabPage4.TabIndex = 1;
            tabPage4.Text = "tabPage4";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // EmployeeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(142, 202, 230);
            ClientSize = new Size(1013, 494);
            Controls.Add(cuiTabControl1);
            Name = "EmployeeForm";
            Text = "EmployeeForm";
            cuiTabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiTabControl cuiTabControl1;
        private TabPage StockPage;
        private TabPage UsersPage;
        private TabPage tabPage3;
        private TabPage tabPage4;
    }
}