namespace Web_App.DTO
{
    public class OrderItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtOrderTime { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderItem(){}
    }
}
