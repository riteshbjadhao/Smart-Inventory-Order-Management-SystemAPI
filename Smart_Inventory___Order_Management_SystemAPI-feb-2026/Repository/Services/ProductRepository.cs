using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Interfaces;

namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Services
{
    public class ProductRepository : IProductRepository
    {
        private readonly Data.AppDbContext _context;

        public ProductRepository(Data.AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Models.Product> GetAllProducts() => _context.products.ToList();

        public Models.Product GetProductById(int id) => _context.products.Find(id);
        public void Add(Models.Product product)
        {
            _context.products.Add(product);
            _context.SaveChanges();
        }

        public void Update(Models.Product product)
        {
            _context.products.Update(product);
            _context.SaveChanges();
        }

        public void Delete(Models.Product product)
        {
            _context.products.Remove(product);
            _context.SaveChanges();
        }

    }
}
