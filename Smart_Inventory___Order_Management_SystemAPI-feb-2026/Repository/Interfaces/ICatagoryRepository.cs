using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Models;

namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Interfaces
{
    public interface ICatagoryRepository
    {
        IEnumerable<Catagory> GetAllCatagories();
        Catagory GetCatagoryId(int id);

        void Add(Catagory catagory);
        void Update(Catagory catagory);
        void Delete(Catagory catagory);
    }
}
