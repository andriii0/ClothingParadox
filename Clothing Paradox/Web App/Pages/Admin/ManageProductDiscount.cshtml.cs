using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Web_App.Pages.Admin
{
    [Authorize(Roles = $"{nameof(Role.Admin)},{nameof(Role.SalesManager)}")]
    public class ManageProductDiscountModel : PageModel
    {
        public Product product { get; set; }

        private ProductManager productManager;
        private DiscountManager discountManager;

        public string? Message { get; set; }

        public ManageProductDiscountModel(ProductManager productManager, DiscountManager discountManager)
        {
            this.productManager = productManager;
            this.discountManager = discountManager;
        }

        public IActionResult? OnGet(int productId, string? errorMsg, string? message)
        {
            try
            {
                product = productManager.GetProductInfo(productId);
                if (!string.IsNullOrEmpty(errorMsg))
                {
                    ModelState.AddModelError(string.Empty, errorMsg);
                }
                if (!string.IsNullOrEmpty(message))
                {
                    Message = message;
                }
            }
            catch (InvalidOperationException e)
            {
                OnGet(productId, errorMsg: "Product not found", message: null);
            }
            return Page();
        }

        public IActionResult? OnPostDeleteDiscount(int productId, int discountId)
        {
            try
            {
                discountManager.DeleteDiscount(discountId);
                OnGet(productId: productId, errorMsg: null, message: "Discount was deleted successfully!");
            }
            catch (Exception e)
            {
                OnGet(productId: productId, errorMsg: "Could not delete discount : " + e.Message, message: null);
            }

            return Page();
        }

        public IActionResult OnPostCreateDiscount(int productId, string discountName, decimal discountValue, bool isPercentage)
        {
            try
            {
                if (discountValue > 0)
                {
                    Discount discount = new Discount(
                        id: 0,
                        name: discountName,
                        value: discountValue,
                        isPercentage: isPercentage,
                        productId: productId
                    );

                    discountManager.CreateDiscount(discount);
                    OnGet(productId: productId, errorMsg: null, message: "Discount created successfully!");
                }
                else
                {
                    OnGet(productId: product.Id, errorMsg: "You can`t make discount negative", message: null);
                }
            }
            catch (Exception e)
            {
                OnGet(productId: product.Id, errorMsg: "Could not create discount: " + e.Message, message: null);
            }

            return Page();
        }
    }
}
