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
        bool AddTag(Tag tag);
        bool UpdateTag(Tag tag);
        bool DeleteTag(Tag tag);
        bool AddTagToProduct(int productId, int tagId); 
        bool RemoveTagFromProduct(int productId, int tagId);
        List<Tag> GetProductTags(int id);
        List<Tag> GetAllTags();
        bool IsTagAssignedToProduct(int productId, int tagId);
        List<int> GetProductIdsByTags(List<int> tagIds);
    }
}
