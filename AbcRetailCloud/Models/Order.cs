namespace AbcRetailCloud.Models
{
    public class Order
    {
        public string orderId { get; set; }
        public string productId { get; set; }
        public string name { get; set; }
        public decimal price { get; set; }
        public string status { get; set; }
    }
}
