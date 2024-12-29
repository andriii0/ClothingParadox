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
        bool AddProductImage(int productId, string imageUrl);
        bool DeleteProductImage(int imageId);
        bool DeleteProductImages(int productId);

        int GetImageIdByUrl(string imageUrl);
    }
}
