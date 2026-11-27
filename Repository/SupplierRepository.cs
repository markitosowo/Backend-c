using System;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository;

public class SupplierRepository : IRepository<Supplier>
{
    private StoreContext _context;

    public SupplierRepository(StoreContext context)
    {
        _context = context;
    }

    public async Task Add(Supplier entity) =>
        await _context.Suppliers.AddAsync(entity);

    public void Delete(Supplier entity) =>
        _context.Suppliers.Remove(entity);

    public async Task<IEnumerable<Supplier>> Get() =>
        await _context.Suppliers.ToListAsync();

    public async Task<Supplier> GetById(int id) =>
        await _context.Suppliers.FindAsync(id);

    public async Task save() =>
        await _context.SaveChangesAsync();

    public void Update(Supplier entity)
    {
        _context.Suppliers.Attach(entity);
        _context.Suppliers.Entry(entity).State = EntityState.Modified;
    }
}
