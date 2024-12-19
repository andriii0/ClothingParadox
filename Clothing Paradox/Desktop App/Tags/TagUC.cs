using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLLClassLibrary.Entities;

namespace Desktop_App.Tags
{
    public partial class TagUC : UserControl
    {
        private Tag tag;
        private bool isAssigned;
        public event EventHandler<Tag> TagClicked;

        public TagUC(Tag tag, bool isAssigned)
        {
            InitializeComponent();
            this.tag = tag;
            this.isAssigned = isAssigned;
            TagNameLbl.Content = tag.Name;

            TagPanel.PanelColor = isAssigned ? Color.LightGreen : Color.LightGray;

            TagPanel.Click += (sender, e) => TagClicked?.Invoke(this, tag);
            TagNameLbl.Click += (sender, e) => TagClicked?.Invoke(this, tag);
        }
    }
}
