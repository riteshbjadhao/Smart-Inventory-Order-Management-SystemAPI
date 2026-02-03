namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerAddress { get; set; }
        public decimal TotalAmount { get; set; }
        public ICollection<OrderItems> OrderItems { get; set; }
    }
}
