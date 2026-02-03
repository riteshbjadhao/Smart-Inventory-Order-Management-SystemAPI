using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Data;
using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Models;
using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Interfaces;

namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Services
{
    public class CategoryRepository : ICatagoryRepository
    {
        private readonly AppDbContext _context;
        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Catagory> GetAllCatagories() =>_context.catagories.ToList();
        

        public Catagory GetCatagoryId(int id)=> _context.catagories.Find(id);

        public void Add(Catagory catagory)
        {
            _context.catagories.Add(catagory);
            _context.SaveChanges();
        }


        public void Update(Catagory catagory)
        {
            _context.catagories.Update(catagory);
            _context.SaveChanges();
        }

        public void Delete(Catagory catagory)
        {
            _context.catagories.Remove(catagory);
            _context.SaveChanges();
        }
    }
}
