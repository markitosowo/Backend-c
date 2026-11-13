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
//----------------------------------------------------//

  public async Task Add(Supplier entity) =>
    await _context.Supplier.AddAsync(entity);
    

    public void Delete(Supplier entity)=>
    _context.Supplier.Remove(entity);

    public async Task<IEnumerable<Supplier>> Get() =>
    await _context.Supplier.ToListAsync();


    public async Task<Supplier> GetById(int id) => 
    await _context.Supplier.FindAsync(id);

    public async Task save()=>
    await _context.SaveChangesAsync();

    public void Update(Supplier entity)
    {
      _context.Supplier.Attach(entity);
      _context.Supplier.Entry(entity).State = EntityState.Modified;
    }




}
