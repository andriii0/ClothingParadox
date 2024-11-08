using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;


namespace Desktop_App.Products
{
    public partial class ProductsForm : Form
    {

        public ProductsForm(ProductManager productManager)
        {
            InitializeComponent();
            ProductUC productUc = new ProductUC();
            ProductsPanel.Controls.Add(productUc);
        }
    }

}
