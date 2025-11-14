using APPWeb.Models;

namespace APPWeb.Database
{
    public interface IDatabaseRepo
    {
        Task<Item?> GetById(int id);
        Task<IEnumerable<Item>> GetAll();
        Task Add(Item item);
        Task Update(Item item);
        Task Delete(Item item);
    }
}
