using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProject.DAL;

namespace TestProject
{
    [TestClass]
    public class TagTest
    {
        private TagManager tagManager;

        [TestInitialize]
        public void Setup()
        {
            tagManager = new TagManager(new FakeTagDB());
        }

        [TestMethod]
        public void AddTag_ShouldAddNewTag()
        {
            Tag newTag = new Tag(1, "Sports");

            bool result = tagManager.AddTag(newTag);

            Assert.IsTrue(result);
            Assert.AreEqual(1, tagManager.GetAllTags().Count);
            Assert.AreEqual("Sports", tagManager.GetAllTags()[0].Name);
        }

        [TestMethod]
        public void AddTag_ShouldNotAddDuplicateTag()
        {
            Tag newTag = new Tag(1, "Sports");
            tagManager.AddTag(newTag);

            bool result = tagManager.AddTag(newTag);

            Assert.IsFalse(result);
            Assert.AreEqual(1, tagManager.GetAllTags().Count);
        }

        [TestMethod]
        public void UpdateTag_ShouldUpdateTagName()
        {
            Tag tag = new Tag(1, "Sports");
            tagManager.AddTag(tag);
            Tag updatedTag = new Tag(1, "Fitness");

            bool result = tagManager.UpdateTag(updatedTag);

            Assert.IsTrue(result);
            Assert.AreEqual("Fitness", tagManager.GetAllTags()[0].Name);
        }
        [TestMethod]
        public void UpdateTag_ShouldReturnFalseForNonExistingTag()
        {
            Tag updatedTag = new Tag(1, "Fitness");

            bool result = tagManager.UpdateTag(updatedTag);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void DeleteTag_ShouldRemoveTag()
        {
            Tag tag = new Tag(1, "Sports");
            tagManager.AddTag(tag);

            bool result = tagManager.DeleteTag(tag);

            Assert.IsTrue(result);
            Assert.AreEqual(0, tagManager.GetAllTags().Count);
        }
        [TestMethod]
        public void DeleteTag_ShouldReturnFalseForNonExistingTag()
        {
            Tag tag = new Tag(1, "Sports");

            bool result = tagManager.DeleteTag(tag);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void AddTagToProduct_ShouldAssignTagToProduct()
        {
            Tag tag = new Tag(1, "Sports");
            tagManager.AddTag(tag);

            bool result = tagManager.AddTagToProduct(100, 1);

            Assert.IsTrue(result);
            List<Tag> productTags = tagManager.GetProductTags(100);
            Assert.AreEqual(1, productTags.Count);
            Assert.AreEqual("Sports", productTags[0].Name);
        }
        [TestMethod]
        public void AddTagToProduct_ShouldReturnFalseForInvalidTag()
        {
            bool result = tagManager.AddTagToProduct(100, 1);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void RemoveTagFromProduct_ShouldUnassignTagFromProduct()
        {
            Tag tag = new Tag(1, "Sports");
            tagManager.AddTag(tag);
            tagManager.AddTagToProduct(100, 1);

            bool result = tagManager.RemoveTagFromProduct(100, 1);

            Assert.IsTrue(result);
            List<Tag> productTags = tagManager.GetProductTags(100);
            Assert.AreEqual(0, productTags.Count);
        }
        [TestMethod]
        public void RemoveTagFromProduct_ShouldReturnFalseForNonExistingTagAssignment()
        {
            bool result = tagManager.RemoveTagFromProduct(100, 1);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsTagAssignedToProduct_ShouldReturnTrueIfTagAssigned()
        {
            Tag tag = new Tag(1, "Sports");
            tagManager.AddTag(tag);
            tagManager.AddTagToProduct(100, 1);

            bool result = tagManager.IsTagAssignedToProduct(100, 1);

            Assert.IsTrue(result);
        }
        [TestMethod]
        public void IsTagAssignedToProduct_ShouldReturnFalseIfTagNotAssigned()
        {
            bool result = tagManager.IsTagAssignedToProduct(100, 1);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void GetProductIdsByTags_ShouldReturnCorrectProductIds()
        {
            Tag tag1 = new Tag(1, "Sports");
            Tag tag2 = new Tag(2, "Fitness");
            tagManager.AddTag(tag1);
            tagManager.AddTag(tag2);
            tagManager.AddTagToProduct(100, 1);
            tagManager.AddTagToProduct(100, 2);
            tagManager.AddTagToProduct(200, 1);

            List<int> productIds = tagManager.GetProductIdsByTags(new List<int> { 1, 2 });

            Assert.AreEqual(1, productIds.Count);
            Assert.AreEqual(100, productIds[0]);
        }
        [TestMethod]
        public void GetProductIdsByTags_ShouldReturnEmptyForNonMatchingTags()
        {
            Tag tag1 = new Tag(1, "Sports");
            Tag tag2 = new Tag(2, "Fitness");
            tagManager.AddTag(tag1);
            tagManager.AddTag(tag2);
            tagManager.AddTagToProduct(100, 1);

            List<int> productIds = tagManager.GetProductIdsByTags(new List<int> { 1, 2 });

            Assert.AreEqual(0, productIds.Count);
        }
    }
}