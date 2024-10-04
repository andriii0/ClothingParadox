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
            StockPage = new TabPage();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            UsersPage = new TabPage();
            tabPage1 = new TabPage();
            SuspendLayout();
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
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 46);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1011, 446);
            tabPage1.TabIndex = 2;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // EmployeeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(142, 202, 230);
            ClientSize = new Size(1013, 494);
            Name = "EmployeeForm";
            Text = "EmployeeForm";
            ResumeLayout(false);
        }

        #endregion
        private TabPage StockPage;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage UsersPage;
        private TabPage tabPage1;
    }
}