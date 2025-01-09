using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;

namespace Web_App.DTO
{
    public class ProductModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }
        public string Description { get; set; }
        public string MadeOf { get; set; }
        public string OriginCountry { get; set; }
        public Size Size { get; set; }
        public int AmountInStock { get; set; }
        public decimal Price { get; set; }
        public List<string>? Images { get; set; }
        public List<string>? Tags { get; set; } = new List<string>();
        public DateOnly? ReleaseDate { get; set; }
        public string? CollectionName { get; set; }
        public Condition? Condition { get;  set; }
        public Discount Discount { get; set; }

        public ProductModel(){}

        public ProductModel(Product product)
        {
            Id = product.Id;
            Name = product.Name;
            Brand = product.Brand;
            Description = product.Description;
            MadeOf = product.MadeOf;
            OriginCountry = product.OriginCountry;
            Size = product.Size;
            AmountInStock = product.AmountInStock;
            Price = product.GetPriceWithDiscount();
            Images = product.Images;
            ReleaseDate = product.ReleaseDate;
            Discount = product.discount;

            foreach (Tag tag in product.Tags)
            {
                Tags.Add(tag.Name);
            }

            if (product is VintageProduct vintageProduct)
            {
                Condition = vintageProduct.Condition;
            }
            else if (product is DefaultProduct defaultProduct)
            {
                CollectionName = defaultProduct.CollectionName;
            }
        }

    }
}
