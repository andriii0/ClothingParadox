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
            try
            {
                TagsPanel.Controls.Clear();
                List<Tag> Tags = tagManager.GetAllTags();

                int xOffset = 0;
                int yOffset = 0;
                int maxRowItems = TagsPanel.Width / 200;
                int spacing = 10;

                foreach (Tag tag in Tags)
                {
                    tagUc = new TagUC(tag, false);
                    tagUc.TagClicked += TagUc_TagClicked;

                    tagUc.Location = new Point(xOffset, yOffset);
                    xOffset += tagUc.Width + spacing;

                    if (xOffset + tagUc.Width > TagsPanel.Width)
                    {
                        xOffset = 0;
                        yOffset += tagUc.Height + spacing;
                    }

                    TagsPanel.Controls.Add(tagUc);
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void TagUc_TagClicked(object? sender, Tag tag)
        {
            TagManageForm tagManageForm = new TagManageForm(tag);
            tagManageForm.DeleteTag += () => DeleteTag(tag);
            tagManageForm.ShowDialog();

            try
            {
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
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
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
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception e)
            {
                MessageBox.Show("Tag was not deleted!" + e.Message);
            }
        }

        private void AddTagBtn_Click(object sender, EventArgs e)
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
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Was not created succesfully!" + ex.Message);
                }
            }
        }
    }
}
