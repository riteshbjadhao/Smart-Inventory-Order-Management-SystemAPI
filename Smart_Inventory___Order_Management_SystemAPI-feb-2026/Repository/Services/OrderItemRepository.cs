using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Interfaces;

namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Services
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly Data.AppDbContext _context;
        public OrderItemRepository(Data.AppDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Models.OrderItems> GetAllOrderItems() => _context.orderItems.ToList();
        public Models.OrderItems GetOrderItemById(int id) => _context.orderItems.Find(id);
        public void Add(Models.OrderItems orderItem)
        {
            _context.orderItems.Add(orderItem);
            _context.SaveChanges();
        }
        public void Update(Models.OrderItems orderItem)
        {
            _context.orderItems.Update(orderItem);
            _context.SaveChanges();
        }
        public void Delete(Models.OrderItems orderItem)
        {
            _context.orderItems.Remove(orderItem);
            _context.SaveChanges();
        }   
    }
}
