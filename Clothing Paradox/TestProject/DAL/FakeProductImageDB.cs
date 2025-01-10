using BLLClassLibrary.Interfaces.DALInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject.DAL
{
    public class FakeProductImageDB : IProductImageDAL
    {
        private List<(int Id, int ProductId, string ImageUrl)> productImages = new List<(int, int, string)>();
        private int nextId = 1;

        public List<string> GetProductImages(int productId)
        {
            return productImages
                .Where(image => image.ProductId == productId)
                .Select(image => image.ImageUrl)
                .ToList();
        }


        public bool AddProductImage(int productId, string imageUrl)
        {
            productImages.Add((nextId++, productId, imageUrl));
            return true;
        }

        public bool DeleteProductImage(int imageId)
        {
            var image = productImages.FirstOrDefault(img => img.Id == imageId);
            if (image != default)
            {
                productImages.Remove(image);
                return true;
            }
            return false;
        }

        public bool DeleteProductImages(int productId)
        {
            var imagesToDelete = productImages.Where(img => img.ProductId == productId).ToList();
            if (imagesToDelete.Any())
            {
                productImages = productImages.Except(imagesToDelete).ToList();
                return true;
            }
            return false;
        }

        public int GetImageIdByUrl(string imageUrl)
        {
            var image = productImages.FirstOrDefault(img => img.ImageUrl == imageUrl);
            return image != default ? image.Id : -1;
        }
    }
}
