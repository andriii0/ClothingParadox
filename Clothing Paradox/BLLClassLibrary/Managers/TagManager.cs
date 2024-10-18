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

        public void AddTag(Tag tag)
        {
            tagDAL.AddTag(tag);
        }

        public void UpdateTag(Tag tag)
        {
            tagDAL.UpdateTag(tag);
        }

        public void DeleteTag(Tag tag)
        {
            tagDAL.DeleteTag(tag);
        }

        public void AddTagToProduct(int productId, int tagId)
        {
            tagDAL.AddTagToProduct(productId, tagId);
        }
    }
}
