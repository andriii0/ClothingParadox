using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Interfaces.DALInterfaces
{
    public interface IProductImageDAL
    {
        List<string> GetProductImages(int productId);
        void AddProductImage(int productId, string imageUrl);
        void DeleteProductImage(int imageId);
        int GetImageIdByUrl(string imageUrl);
    }
}
