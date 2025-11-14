using APPWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace APPWeb.Database
{
    public class DatabaseRepo : IDatabaseRepo
    {
        private readonly AppDbContext _context;

        public DatabaseRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task Add(Item item)
        {
            await _context.Items.AddAsync(item);
        }

        public async Task Delete(Item item)
        {
            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Item>> GetAll()
        {
            return await _context.Items.ToListAsync();
        }

        public async Task<Item?> GetById(int id)
        {
            return await _context.Items.FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task Update(Item item)
        {
            _context.Items.Update(item);
            await _context.SaveChangesAsync();
        }
    }
}
