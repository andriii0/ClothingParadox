using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Web_App.Pages.Admin
{
    [Authorize]
    public class ManageProductDiscountModel : PageModel
    {
        public Product? product { get; set; }

        private ProductManager productManager;
        private DiscountManager discountManager;

        public ManageProductDiscountModel(ProductManager productManager, DiscountManager discountManager)
        {
            this.productManager = productManager;
            this.discountManager = discountManager;
        }

        public IActionResult? OnGet(int productId, string? errorMsg, string? message)
        {
            if (!User.IsInRole(Role.Admin.ToString()) || !User.IsInRole(Role.SalesManager.ToString()))
            {
                return RedirectToPage("/Account/Login", new { errorMsg = "You are not admin!." });
            }


            product = productManager.GetProductInfo(productId);
            return Page();
        }

        public IActionResult? OnPostDeleteDiscount(int discountId)
        {
            try
            {
                discountManager.DeleteDiscount(discountId);
                OnGet(productId: product.Id, errorMsg: null, message: "Discount was deleted successfully!");
            }
            catch (NullReferenceException e)
            {
                OnGet(productId: product.Id, errorMsg: "Could not delete discount : " + e.Message, message: null);
            }

            return Page();
        }

        public IActionResult OnPostCreateDiscount(int productId, string discountName, decimal discountValue, bool isPercentage)
        {
            try
            {
                var discount = new Discount(
                    id: 0,
                    name: discountName,
                    value: discountValue,
                    isPercentage: isPercentage,
                    productId: productId
                );

                discountManager.CreateDiscount(discount);
                OnGet(productId: product.Id, errorMsg: null, message: "Discount created successfully!");
            }
            catch (Exception e)
            {
                OnGet(productId: product.Id, errorMsg: "Could not create discount: " + e.Message, message: null);
            }

            return Page();
        }
    }
}
