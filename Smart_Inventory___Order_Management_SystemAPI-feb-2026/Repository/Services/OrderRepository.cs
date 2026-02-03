using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Interfaces;

namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Services
{
    public class OrderRepository : IOrderRepository
    {
        private readonly Data.AppDbContext _context;
        public OrderRepository(Data.AppDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Models.Order> GetAllOrders() => _context.orders.ToList();
        public Models.Order GetOrderById(int id) => _context.orders.Find(id);
        public void Add(Models.Order order)
        {
            _context.orders.Add(order);
            _context.SaveChanges();
        }
        public void Update(Models.Order order)
        {
            _context.orders.Update(order);
            _context.SaveChanges();
        }
        public void Delete(Models.Order order)
        {
            _context.orders.Remove(order);
            _context.SaveChanges();
        }
    }
}
