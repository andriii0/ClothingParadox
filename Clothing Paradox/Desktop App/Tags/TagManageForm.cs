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
    public partial class TagManageForm : Form
    {
        private Tag tag;
        public string TagName { get; private set; }
        public event Action DeleteTag;

        public TagManageForm(Tag tag)
        {
            InitializeComponent();

            this.tag = tag;
            NameTxtBox.Text = tag.Name;
            IdLbl.Content = $"Id: {tag.Id}";
        }

        private void ApproveChangesBtn_Click(object sender, EventArgs e)
        {
            TagName = NameTxtBox.Text;
            this.Close();
        }

        private void DeleteTagBtn_Click(object sender, EventArgs e)
        {
            DeleteTag?.Invoke();
            this.Close();
        }
    }
}
