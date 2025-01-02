using System.ComponentModel.DataAnnotations;

namespace Web_App.DTO
{
    public class OrderDetailsModel
    {
        [Required]
        public string Address { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string Country { get; set; }

        [Required]
        public string PostalCode { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        public OrderDetailsModel(){}

        public OrderDetailsModel(string address, string city, string country, string postalCode, string paymentMethod)
        {
            this.Address = address;
            this.City = city;
            this.Country = country;
            this.PostalCode = postalCode;
            this.PaymentMethod = paymentMethod;
        }
    }
}
