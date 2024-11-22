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
        public DateOnly? ReleaseDate { get; set; }
        public string? CollectionName { get; set; }
        public Condition? Condition { get;  set; }

        public ProductModel(){}
    }
}
