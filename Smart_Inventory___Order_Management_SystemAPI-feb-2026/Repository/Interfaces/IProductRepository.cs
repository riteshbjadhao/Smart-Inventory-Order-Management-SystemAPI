namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Interfaces
{
    public interface IProductRepository
    {
        IEnumerable<Models.Product> GetAllProducts();

        Models.Product GetProductById(int id);
        void Add(Models.Product product);
        void Update(Models.Product product);
        void Delete(Models.Product product);

    }
}
