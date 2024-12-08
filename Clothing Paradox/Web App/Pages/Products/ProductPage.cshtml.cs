using BLLClassLibrary.Entities;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_App.DTO;
using Web_App.Helpers;

namespace Web_App.Pages.Products
{
    public class ProductPageModel : PageModel
    {
        public ProductManager productManager;

        [BindProperty]
        public ProductModel productModel { get; set; }

        [BindProperty]
        public int SelectedQuantity { get; set; }

        public ProductPageModel(ProductManager productManager)
        {
            this.productManager = productManager;
        }
        public IActionResult? OnGet(int? productId)
        {
            if (productId == null)
            {
                ModelState.AddModelError("", "Product was not found.");
                return RedirectToPage("/Products/Index");
            }
            Product product = productManager.GetProductInfo((int)productId);
            if (product == null)
            {
                ModelState.AddModelError("", "Product was not found.");
                return RedirectToPage("/Products/Index");
            }
            InitializeProductModel(product);

            return Page();
        }

        private void InitializeProductModel(Product product)
        {
            productModel = new ProductModel
            {
                Id = product.Id,
                Name = product.Name,
                Brand = product.Brand,
                Description = product.Description,
                Price = product.GetPriceWithDiscount(),
                Images = product.Images,
                MadeOf = product.MadeOf,
                OriginCountry = product.OriginCountry,
                Size = product.Size,
                ReleaseDate = product.ReleaseDate,
                AmountInStock = product.AmountInStock
            };

            if (product is VintageProduct vintageProduct)
            {
                productModel.Condition = vintageProduct.Condition;
            }
            else if (product is DefaultProduct defaultProduct)
            {
                productModel.CollectionName = defaultProduct.CollectionName;
            }
        }

        public IActionResult OnPostAddToCart(int productId)
        {
            try
            {
                Product product = productManager.GetProductInfo(productId);
                if (product == null)
                {
                    ModelState.AddModelError("", "Product not found.");
                    return Page();
                }

                CartItem cartItem = new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.GetPriceWithDiscount(),
                    Quantity = SelectedQuantity
                };

                HttpContext.Session.AddToCart(cartItem, productManager);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An unexpected error occurred. Please try again later.");
            }

            return Page();
        }

    }
}
