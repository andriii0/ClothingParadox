using System;
using System.Collections.Generic;
using BLLClassLibrary.Enums;
using BLLClassLibrary.Interfaces.BLLInterfaces;
using BLLClassLibrary.Interfaces.DALInterfaces;

namespace BLLClassLibrary.Entities
{
    public abstract class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Brand { get; private set; }
        public string Description { get; private set; }
        public string MadeOf { get; private set; }
        public string OriginCountry { get; private set; }
        public Size Size { get; private set; }
        public int AmountInStock { get; set; } //public set due to cart service
        public decimal Price { get; set; }
        public List<Tag>? Tags { get; set; }
        public List<string>? Images { get; set; }
        public int SalesCount { get; set; }
        public DateOnly? ReleaseDate { get; private set; }
        public IDiscountStrategy? DiscountStrategy { get; set; }
        public Discount? discount { get; set; }

        public Product(int id, string name, string brand, string description, string madeOf, string originCountry, Size size,
            int amountInStock, decimal price, List<Tag>? tags, List<string>? images, int salesCount, DateOnly? releaseDate, Discount? discount)
        {
            this.Id = id;
            this.Name = name;
            this.Brand = brand;
            this.Description = description;
            this.MadeOf = madeOf;
            this.OriginCountry = originCountry;
            this.Size = size;
            this.AmountInStock = amountInStock;
            this.Price = price; 
            this.Tags = tags ?? new List<Tag>();
            this.Images = images ?? new List<string>();
            this.SalesCount = salesCount;
            this.ReleaseDate = releaseDate;
            this.DiscountStrategy = null;
            this.discount = discount;

            if (Images.Count == 0 )
            {
                Images.Add("https://blocks.astratic.com/img/general-img-landscape.png"); // basic link
            }
        }

        public decimal GetPriceWithDiscount()
        {
            if (DiscountStrategy == null || discount == null)
            {
                return this.Price;
            }
            return this.DiscountStrategy.ApplyDiscount(this.Price, discount);
        }
        public virtual decimal GetRecommendedPrice()
        {
            return Price;
        }
    }
}