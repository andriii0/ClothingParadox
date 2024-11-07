namespace Desktop_App.Dashboards
{
    partial class DashboardForm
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
            cuiLabel2 = new CuoreUI.Controls.cuiLabel();
            cuiLabel1 = new CuoreUI.Controls.cuiLabel();
            cuiChartLine1 = new CuoreUI.Controls.Charts.cuiChartLine();
            SuspendLayout();
            // 
            // cuiLabel2
            // 
            cuiLabel2.BackColor = Color.Transparent;
            cuiLabel2.Content = "\\*charts\\ and\\ short\\ info\\ will\\ be\\ made\\ later\\ on";
            cuiLabel2.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            cuiLabel2.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center;
            cuiLabel2.Location = new Point(370, 517);
            cuiLabel2.Margin = new Padding(4, 3, 4, 3);
            cuiLabel2.Name = "cuiLabel2";
            cuiLabel2.Size = new Size(404, 71);
            cuiLabel2.TabIndex = 5;
            // 
            // cuiLabel1
            // 
            cuiLabel1.BackColor = Color.Transparent;
            cuiLabel1.Content = "Welcome\\ to\\ Clothing\\ Paradox\\ employee\\ application!";
            cuiLabel1.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            cuiLabel1.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center;
            cuiLabel1.Location = new Point(215, 78);
            cuiLabel1.Margin = new Padding(4, 3, 4, 3);
            cuiLabel1.Name = "cuiLabel1";
            cuiLabel1.Size = new Size(404, 71);
            cuiLabel1.TabIndex = 4;
            // 
            // cuiChartLine1
            // 
            cuiChartLine1.AutoMaxValue = false;
            cuiChartLine1.AxisColor = Color.Gray;
            cuiChartLine1.ChartLineColor = Color.FromArgb(255, 106, 0);
            cuiChartLine1.ChartPadding = 40;
            cuiChartLine1.DataPoints = new float[]
    {
    100F,
    90F,
    80F,
    75F,
    70F,
    65F,
    60F
    };
            cuiChartLine1.DayColor = Color.DarkGray;
            cuiChartLine1.Font = new Font("Microsoft YaHei UI", 8.25F);
            cuiChartLine1.GradientBackground = true;
            cuiChartLine1.Location = new Point(134, 155);
            cuiChartLine1.Margin = new Padding(4, 3, 4, 3);
            cuiChartLine1.MaxValue = 100F;
            cuiChartLine1.Name = "cuiChartLine1";
            cuiChartLine1.PointColor = Color.FromArgb(255, 106, 0);
            cuiChartLine1.ShortDates = true;
            cuiChartLine1.Size = new Size(578, 340);
            cuiChartLine1.TabIndex = 3;
            cuiChartLine1.UseBezier = false;
            cuiChartLine1.UsePercent = true;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(228, 228, 228);
            ClientSize = new Size(909, 667);
            Controls.Add(cuiLabel2);
            Controls.Add(cuiLabel1);
            Controls.Add(cuiChartLine1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "DashboardForm";
            Text = "Employees";
            ResumeLayout(false);
        }

        #endregion

        private CuoreUI.Controls.cuiLabel cuiLabel2;
        private CuoreUI.Controls.cuiLabel cuiLabel1;
        private CuoreUI.Controls.Charts.cuiChartLine cuiChartLine1;
    }
}