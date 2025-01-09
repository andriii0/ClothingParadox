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
using BLLClassLibrary.Managers;

namespace Desktop_App.Tags
{
    public partial class ProductManageTags : Form
    {
        private const int MaxTagsAllowed = 5; // Maximum tags allowed for a product
        private TagManager tagManager;
        public List<Tag> assignedTags { get; set; }

        public ProductManageTags(TagManager tagManager, List<Tag> assignedTags)
        {
            InitializeComponent();

            this.tagManager = tagManager;
            this.assignedTags = new List<Tag>(assignedTags);

            LoadTags();
        }
        private void LoadTags()
        {
            try
            {
                List<Tag> allTags = tagManager.GetAllTags();

                TagsBorder.Controls.Clear();
                AssignedTagsBorder.Controls.Clear();

                int tagsYOffset = 0;
                int assignedTagsYOffset = 0;

                foreach (var tag in allTags)
                {
                    bool isAssigned = assignedTags.Any(t => t.Id == tag.Id);
                    var tagUC = new TagUC(tag, isAssigned);

                    tagUC.TagClicked += TagUC_TagClicked;

                    int tagUCWidth = tagUC.Width;
                    int tagsBorderCenterX = (TagsBorder.Width - tagUCWidth) / 2;
                    int assignedTagsBorderCenterX = (AssignedTagsBorder.Width - tagUCWidth) / 2;

                    if (isAssigned)
                    {
                        tagUC.Location = new Point(assignedTagsBorderCenterX, assignedTagsYOffset);
                        AssignedTagsBorder.Controls.Add(tagUC);
                        assignedTagsYOffset += tagUC.Height + 5;
                    }
                    else
                    {
                        tagUC.Location = new Point(tagsBorderCenterX, tagsYOffset);
                        TagsBorder.Controls.Add(tagUC);
                        tagsYOffset += tagUC.Height + 5;
                    }
                }

                TagsBorder.AutoScroll = true;
                AssignedTagsBorder.AutoScroll = true;

                TagsBorder.AutoScrollMinSize = new Size(0, tagsYOffset);
                AssignedTagsBorder.AutoScrollMinSize = new Size(0, assignedTagsYOffset);

                UpdateTagPanels(assignedTags.Count);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void TagUC_TagClicked(object sender, Tag tag)
        {
            if (assignedTags.Contains(tag))
            {
                assignedTags.Remove(tag);
            }
            else
            {
                if (assignedTags.Count >= MaxTagsAllowed)
                {
                    MessageBox.Show($"You can only assign up to {MaxTagsAllowed} tags to a product.", "Tag Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                assignedTags.Add(tag);
            }

            LoadTags();
        }


        private void UpdateTagPanels(int assignedTagsCount)
        {
            if (assignedTagsCount >= MaxTagsAllowed)
            {
                TagsBorder.PanelColor = Color.LightGray;
            }
            else
            {
                TagsBorder.PanelColor = Color.White;
            }
        }
    }
}