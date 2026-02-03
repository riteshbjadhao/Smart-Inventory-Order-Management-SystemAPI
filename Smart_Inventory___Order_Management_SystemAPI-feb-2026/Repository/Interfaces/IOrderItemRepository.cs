namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Interfaces
{
    public interface IOrderItemRepository
    {
        IEnumerable<Models.OrderItems> GetAllOrderItems();
        Models.OrderItems GetOrderItemById(int id);
        void Add(Models.OrderItems orderItem);
        void Update(Models.OrderItems orderItem);
        void Delete(Models.OrderItems orderItem);
    }
}
