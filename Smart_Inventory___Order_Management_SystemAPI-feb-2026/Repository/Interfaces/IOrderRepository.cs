namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Interfaces
{
    public interface IOrderRepository
    {
        IEnumerable<Models.Order> GetAllOrders();
        Models.Order GetOrderById(int id);
        void Add(Models.Order order);
        void Update(Models.Order order);
        void Delete(Models.Order order);
    }
}
