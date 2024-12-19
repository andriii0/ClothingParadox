using BLLClassLibrary.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Interfaces.DALInterfaces
{
    public interface ITagDAL
    {
        public bool AddTag(Tag tag);
        public bool UpdateTag(Tag tag);
        public bool DeleteTag(Tag tag);
        public bool AddTagToProduct(int productId, int tagId);
        public List<Tag> GetProductTags(int id);
        public List<Tag> GetAllTags();
    }
}
