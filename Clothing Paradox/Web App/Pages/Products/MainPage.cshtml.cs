using Microsoft.AspNetCore.Mvc.RazorPages;
using BLLClassLibrary.Entities;
using DAL;
using System.Collections.Generic;
using BLLClassLibrary.Managers;

namespace Web_App.Pages.Products
{
    public class IndexModel : PageModel
    {
        public List<Product> Products { get; set; }

        private readonly ProductManager productManager;

        public IndexModel(ProductManager productManager)
        {
            this.productManager = productManager;
        }

        public void OnGet()
        {
            Products = productManager.GetAllProducts();
        }
    }
}
