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
using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using DALClassLibrary;
using Desktop_App.Products;
using Desktop_App.Tags;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;


namespace Desktop_App.Templates
{
    public partial class TagsForm : Form
    {
        private TagManager tagManager;
        private TagUC tagUc;

        public TagsForm(TagManager tagManager)
        {
            InitializeComponent();
            this.tagManager = tagManager;

            TagsPanel.AutoScroll = true;
            LoadTags();
        }

        public void LoadTags()
        {
            List<Tag> Tags = tagManager.GetAllTags();

            int yOffset = 0;
            foreach (Tag Tag in Tags)
            {
                tagUc = new TagUC(Tag, false);
                tagUc.TagClicked += TagUc_TagClicked;

                tagUc.Location = new Point(0, yOffset);
                yOffset += tagUc.Height + 10;

                TagsPanel.Controls.Add(tagUc);
            }
        }

        private void TagUc_TagClicked(object? sender, Tag tag)
        {
            TagManageForm tagManageForm = new TagManageForm(tag);
            tagManageForm.DeleteTag += () => DeleteTag(tag);
            tagManageForm.ShowDialog();

            if (!string.IsNullOrWhiteSpace(tagManageForm.TagName) && tag.Name != tagManageForm.TagName)
            {
                tag.Name = tagManageForm.TagName;

                try
                {
                    tagManager.UpdateTag(tag);
                    MessageBox.Show("Update was succesfull!");
                    LoadTags();
                }
                catch (Exception e)
                {
                    MessageBox.Show("Update was not succesfull!" + e.Message);
                }
            }
        }

        private void DeleteTag(Tag tag)
        {
            try
            {
                tagManager.DeleteTag(tag);
                MessageBox.Show("Tag was deleted!");
                LoadTags();
            }
            catch (Exception e)
            {
                MessageBox.Show("Tag was not deleted!" + e.Message);
            }
        }

        private void AddUsersBtn_Click(object sender, EventArgs e)
        {
            TagCreateForm tagCreateForm = new TagCreateForm();
            tagCreateForm.ShowDialog();

            if (!string.IsNullOrWhiteSpace(tagCreateForm.TagName))
            {
                try
                {
                    Tag newTag = new Tag(0, tagCreateForm.TagName);
                    tagManager.AddTag(newTag);
                    MessageBox.Show("Was created succesfully!");
                    LoadTags();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Was not created succesfully!" + ex.Message);
                }
            }
        }
    }
}
