using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository;

public class InventoryRepository : IRepository<Inventory>
{
    private StoreContext _context;


    public InventoryRepository(StoreContext context)
    {
        _context = context;
    }


    public async Task Add(Inventory entity) =>
        await _context.Inventories.AddAsync(entity);

    public void Delete(Inventory entity) =>
        _context.Inventories.Remove(entity);

    public async Task<IEnumerable<Inventory>> Get() =>
        await _context.Inventories.ToListAsync();

    public async Task<Inventory> GetById(int id) =>
        await _context.Inventories.FindAsync(id);

    public async Task save() =>
        await _context.SaveChangesAsync();

    public void Update(Inventory entity)
    {
        _context.Inventories.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
    }
}
