using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject.DAL
{
    public class FakeTagDB : ITagDAL
    {
        private readonly List<Tag> tags = new();
        private readonly Dictionary<int, List<int>> productTags = new();

        public bool AddTag(Tag tag)
        {
            if (tags.Any(t => t.Id == tag.Id)) return false;
            tags.Add(tag);
            return true;
        }

        public bool UpdateTag(Tag tag)
        {
            var existingTag = tags.FirstOrDefault(t => t.Id == tag.Id);
            if (existingTag == null) return false;

            existingTag.Name = tag.Name;
            return true;
        }

        public bool DeleteTag(Tag tag)
        {
            return tags.Remove(tag);
        }

        public bool AddTagToProduct(int productId, int tagId)
        {
            if (!tags.Any(t => t.Id == tagId)) return false;

            if (!productTags.ContainsKey(productId))
            {
                productTags[productId] = new List<int>();
            }

            if (productTags[productId].Contains(tagId)) return false;

            productTags[productId].Add(tagId);
            return true;
        }

        public bool RemoveTagFromProduct(int productId, int tagId)
        {
            if (!productTags.ContainsKey(productId)) return false;

            return productTags[productId].Remove(tagId);
        }

        public List<Tag> GetProductTags(int productId)
        {
            if (!productTags.ContainsKey(productId)) return new List<Tag>();

            return productTags[productId]
                .Select(tagId => tags.FirstOrDefault(t => t.Id == tagId))
                .Where(tag => tag != null)
                .ToList();
        }

        public List<Tag> GetAllTags()
        {
            return tags.ToList();
        }

        public bool IsTagAssignedToProduct(int productId, int tagId)
        {
            return productTags.ContainsKey(productId) && productTags[productId].Contains(tagId);
        }

        public List<int> GetProductIdsByTags(List<int> tagIds)
        {
            return productTags
                .Where(pt => tagIds.All(tagId => pt.Value.Contains(tagId)))
                .Select(pt => pt.Key)
                .ToList();
        }
    }
}
