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
        public void AddTag(Tag tag);
        public void UpdateTag(Tag tag);
        public void DeleteTag(Tag tag);
        public void AddTagToProduct(int productId, int tagId);
        public List<Tag> GetProductTags(int id);

    }
}
