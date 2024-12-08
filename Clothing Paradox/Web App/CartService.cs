using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Collections.Generic;
using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using Web_App.DTO;

namespace Web_App.Helpers
{
    public static class CartService
    {
        private const string CartKey = "Cart";

        //extension methods (this ISession session)
        public static List<CartItem> GetCart(this ISession session)
        {
            string? cartJson = session.GetString(CartKey);
            return string.IsNullOrEmpty(cartJson)
                ? new List<CartItem>()
                : JsonConvert.DeserializeObject<List<CartItem>>(cartJson);
        }

        public static void SaveCart(this ISession session, List<CartItem> cart)
        {
            string cartJson = JsonConvert.SerializeObject(cart);
            session.SetString(CartKey, cartJson);
        }

        public static void AddToCart(this ISession session, CartItem item, ProductManager productManager)
        {
            List<CartItem> cart = session.GetCart();
            CartItem existingItem = cart.Find(x => x.ProductId == item.ProductId);

            Product product = productManager.GetProductInfo(item.ProductId);

            if (product == null || product.AmountInStock <= 0)
                throw new InvalidOperationException("Product is not available.");

            int availableStock = product.AmountInStock;

            if (existingItem != null)
            {
                availableStock -= existingItem.Quantity;
            }

            if (item.Quantity > availableStock)
            {
                throw new InvalidOperationException($"Only {availableStock} items are available in stock.");
            }

            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                cart.Add(item);
            }

            productManager.UpdateProductStock(item.ProductId, -item.Quantity);

            session.SaveCart(cart);
        }

        public static void RemoveFromCart(this ISession session, int productId, ProductManager productManager)
        {
            List<CartItem> cart = session.GetCart();
            CartItem existingItem = cart.Find(x => x.ProductId == productId);

            if (existingItem != null)
            {
                productManager.UpdateProductStock(productId, existingItem.Quantity);
                cart.Remove(existingItem);
            }

            session.SaveCart(cart);
        }

        public static void ClearCart(this ISession session, ProductManager productManager)
        {
            List<CartItem> cart = session.GetCart();

            foreach (var item in cart)
            {
                productManager.UpdateProductStock(item.ProductId, item.Quantity);
            }

            session.Remove(CartKey);
        }
    }
}