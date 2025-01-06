using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;

namespace BLLClassLibrary.Managers
{
    public class TagManager
    {
        private ITagDAL tagDAL;
        public TagManager(ITagDAL tagDAL)
        {
            this.tagDAL = tagDAL;
        }

        public bool AddTag(Tag tag)
        {
            return tagDAL.AddTag(tag);
        }

        public bool UpdateTag(Tag tag)
        {
            return tagDAL.UpdateTag(tag);
        }

        public bool DeleteTag(Tag tag)
        {
            return tagDAL.DeleteTag(tag);
        }

        public bool AddTagToProduct(int productId, int tagId)
        {
            return tagDAL.AddTagToProduct(productId, tagId);
        }
        public bool RemoveTagFromProduct(int productId, int tagId)
        {
            return tagDAL.RemoveTagFromProduct(productId, tagId);
        }
        public List<Tag> GetProductTags(int id)
        {
            return tagDAL.GetProductTags(id);
        }

        public List<Tag> GetAllTags()
        {
            return tagDAL.GetAllTags();
        }

        public bool IsTagAssignedToProduct(int productId, int tagId)
        {
            return tagDAL.IsTagAssignedToProduct(productId, tagId);
        }

        public List<int> GetProductIdsByTags(List<int> tagIds)
        {
            return tagDAL.GetProductIdsByTags(tagIds);
        }
    }
}
