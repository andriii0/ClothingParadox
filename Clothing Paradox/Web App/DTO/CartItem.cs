using BLLClassLibrary.Entities;

namespace Web_App.DTO
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public CartItem()
        { }
        public CartItem(int productId, Product? product, int quantity)
        {
            ProductId = productId;
            Quantity = quantity;
        }
    }
}