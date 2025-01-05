using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desktop_App.Tags
{
    public partial class TagCreateForm : Form
    {
        public string TagName { get; private set; }

        public TagCreateForm()
        {
            InitializeComponent();
        }

        private void CreateTagBtn_Click(object sender, EventArgs e)
        {
            TagName = NameTxtBox.Text ;
            this.Close();
        }
    }
}
