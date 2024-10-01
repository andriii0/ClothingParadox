using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLClassLibrary.Entities
{
    public class StockProduct
    {
        public int amount { get; private set; }
        public Product product { get; private set; }

        public StockProduct(int amount, Product product)
        {
            this.amount = amount;
            this.product = product;
        }
    }
}
