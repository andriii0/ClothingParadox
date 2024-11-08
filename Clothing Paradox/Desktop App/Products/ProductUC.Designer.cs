namespace Desktop_App.Products
{
    partial class ProductUC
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
            Panel = new CuoreUI.Controls.cuiBorder();
            pictureBox = new PictureBox();
            Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // Panel
            // 
            Panel.Controls.Add(pictureBox);
            Panel.Dock = DockStyle.Fill;
            Panel.Location = new Point(0, 0);
            Panel.Name = "Panel";
            Panel.OutlineThickness = 1F;
            Panel.PanelColor = Color.FromArgb(232, 232, 232);
            Panel.PanelOutlineColor = Color.FromArgb(232, 232, 232);
            Panel.Rounding = new Padding(20);
            Panel.Size = new Size(434, 271);
            Panel.TabIndex = 0;
            // 
            // pictureBox
            // 
            pictureBox.Image = Properties.Resources._1;
            pictureBox.Location = new Point(3, 12);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(428, 240);
            pictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox.TabIndex = 0;
            pictureBox.TabStop = false;
            // 
            // ProductUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(Panel);
            Name = "ProductUC";
            Size = new Size(434, 271);
            Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiBorder Panel;
        private PictureBox pictureBox;
    }
}
