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
        private Product product;
        private TagManager tagManager;

        public ProductManageTags(Product product, TagManager tagManager)
        {
            InitializeComponent();
            this.product = product;
            this.tagManager = tagManager;


            LoadTags();
        }

        private void LoadTags()
        {
            List<Tag> allTags = tagManager.GetAllTags();
            List<Tag> assignedTags = tagManager.GetProductTags(product.Id);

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



        private void TagUC_TagClicked(object sender, Tag tag)
        {
            List<Tag> assignedTags = tagManager.GetProductTags(product.Id);

            if (tagManager.IsTagAssignedToProduct(product.Id, tag.Id))
            {
                tagManager.RemoveTagFromProduct(product.Id, tag.Id);
            }
            else
            {
                if (assignedTags.Count >= MaxTagsAllowed)
                {
                    MessageBox.Show($"You can only assign up to {MaxTagsAllowed} tags to a product.", "Tag Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                tagManager.AddTagToProduct(product.Id, tag.Id);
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