namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Models
{
    public class OrderItems
    {
        public int Id { get; set; }
       
        public int ProductId { get; set; }
        public Product Product { get; set; }


        public int Quantity { get; set; }
        
    }
}
