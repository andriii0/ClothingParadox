using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Interfaces.DALInterfaces;

namespace BLLClassLibrary.Managers
{
    public class ProductManager
    {
        private IProductDAL productDAL;
        private DiscountManager discountManager;

        public ProductManager(IProductDAL productDAL, DiscountManager discountManager)
        {
            this.productDAL = productDAL;
            this.discountManager = discountManager;
        }

        public bool AddProduct(Product product)
        {
            return productDAL.AddProduct(product);
        }

        public bool UpdateProduct(Product product)
        {
            return productDAL.UpdateProduct(product);
        }

        public bool DeleteProduct(Product product)
        {
            return productDAL.DeleteProduct(product);
        }

        public Product GetProductInfo(int id)
        {
            return productDAL.GetProductInfo(id);
        }


        public List<Product> GetAllProducts()
        {
            return productDAL.GetAllProducts();
        }

        //algorithm for discount if product is low stock
        public void ApplyDiscountForLowStockProducts(int threshold, decimal discountValue, bool isPercentage)
        {
            List<Product> products = GetAllProducts();

            foreach (var product in products)
            {
                // Проверяем, есть ли скидка для текущего продукта
                var existingDiscount = discountManager.GetDiscountByProductId(product.Id);

                if (product.AmountInStock < threshold && existingDiscount == null)
                {
                    // Создаём новую скидку
                    var discount = new Discount(
                        0,
                        "Low stock discount",
                        discountValue,
                        isPercentage,
                        product.Id
                    );

                    if (!discountManager.CreateDiscount(discount))
                    {
                        throw new Exception($"Не удалось создать скидку для продукта {product.Name}.");
                    }

                    // Применяем скидку к цене продукта
                    product.Price = discountManager.ApplyDiscount(discount, product.Price);
                    UpdateProduct(product); // Сохраняем обновлённую цену продукта
                }
            }
        }

    }
}
