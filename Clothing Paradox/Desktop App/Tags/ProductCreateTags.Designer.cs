namespace Desktop_App.Tags
{
    partial class ProductCreateTags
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
            AssignedTagsBorder = new CuoreUI.Controls.cuiBorder();
            TagsBorder = new CuoreUI.Controls.cuiBorder();
            SuspendLayout();
            // 
            // AssignedTagsBorder
            // 
            AssignedTagsBorder.Location = new Point(414, 12);
            AssignedTagsBorder.Name = "AssignedTagsBorder";
            AssignedTagsBorder.OutlineThickness = 1F;
            AssignedTagsBorder.PanelColor = Color.FromArgb(247, 247, 247);
            AssignedTagsBorder.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            AssignedTagsBorder.Rounding = new Padding(15);
            AssignedTagsBorder.Size = new Size(377, 396);
            AssignedTagsBorder.TabIndex = 3;
            // 
            // TagsBorder
            // 
            TagsBorder.Location = new Point(12, 12);
            TagsBorder.Name = "TagsBorder";
            TagsBorder.OutlineThickness = 1F;
            TagsBorder.PanelColor = Color.FromArgb(247, 247, 247);
            TagsBorder.PanelOutlineColor = Color.FromArgb(247, 247, 247);
            TagsBorder.Rounding = new Padding(15);
            TagsBorder.Size = new Size(377, 396);
            TagsBorder.TabIndex = 2;
            // 
            // ProductCreateTags
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(803, 420);
            Controls.Add(AssignedTagsBorder);
            Controls.Add(TagsBorder);
            Name = "ProductCreateTags";
            Text = "ProductCreateTags";
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiBorder AssignedTagsBorder;
        private CuoreUI.Controls.cuiBorder TagsBorder;
    }
}