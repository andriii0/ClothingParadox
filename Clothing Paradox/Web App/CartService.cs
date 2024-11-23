using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Collections.Generic;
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

        public static void AddToCart(this ISession session, CartItem item)
        {
            List<CartItem> cart = session.GetCart();
            CartItem existingItem = cart.Find(x => x.ProductId == item.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                cart.Add(item);
            }

            session.SaveCart(cart);
        }

        public static void RemoveFromCart(this ISession session, int productId)
        {
            List<CartItem> cart = session.GetCart();
            cart.RemoveAll(x => x.ProductId == productId);
            session.SaveCart(cart);
        }

        public static void ClearCart(this ISession session)
        {
            session.Remove(CartKey);
        }
    }
}