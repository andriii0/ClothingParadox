using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desktop_App.Products
{
    public partial class ProductImageAdd : Form
    {
        public string imageLink { get; private set; }

        public ProductImageAdd()
        {
            InitializeComponent();
        }

        private void ApproveBtn_Click(object sender, EventArgs e)
        {
            imageLink = LinkTxtBox.Text;
            this.Close();
        }
    }
}
