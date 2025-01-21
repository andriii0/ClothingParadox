namespace Desktop_App.Tags
{
    partial class TagUC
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
            TagPanel = new CuoreUI.Controls.cuiBorder();
            TagNameLbl = new CuoreUI.Controls.cuiLabel();
            TagPanel.SuspendLayout();
            SuspendLayout();
            // 
            // TagPanel
            // 
            TagPanel.Controls.Add(TagNameLbl);
            TagPanel.Dock = DockStyle.Fill;
            TagPanel.Location = new Point(0, 0);
            TagPanel.Name = "TagPanel";
            TagPanel.OutlineThickness = 1F;
            TagPanel.PanelColor = Color.FromArgb(224, 224, 224);
            TagPanel.PanelOutlineColor = Color.FromArgb(224, 224, 224);
            TagPanel.Rounding = new Padding(10);
            TagPanel.Size = new Size(389, 70);
            TagPanel.TabIndex = 0;
            // 
            // TagNameLbl
            // 
            TagNameLbl.BackColor = Color.Transparent;
            TagNameLbl.Content = "Tag\\ name";
            TagNameLbl.Font = new Font("Segoe UI Black", 20.75F, FontStyle.Bold);
            TagNameLbl.ForeColor = Color.FromArgb(60, 60, 60);
            TagNameLbl.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center;
            TagNameLbl.Location = new Point(4, 6);
            TagNameLbl.Margin = new Padding(4, 3, 4, 3);
            TagNameLbl.Name = "TagNameLbl";
            TagNameLbl.Size = new Size(381, 64);
            TagNameLbl.TabIndex = 1;
            // 
            // TagUC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(TagPanel);
            Name = "TagUC";
            Size = new Size(389, 70);
            TagPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiBorder TagPanel;
        private CuoreUI.Controls.cuiLabel TagNameLbl;
    }
}
