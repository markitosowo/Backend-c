using System;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository;

public class SaleRepoitory : IRepository<Sale>
{
  private StoreContext _context;



  public SaleRepoitory(StoreContext context)
  {
    _context = context;
  }

  public async Task Add(Sale entity) =>
      await _context.Sales.AddAsync(entity);

  public void Delete(Sale entity) =>
      _context.Sales.Remove(entity);

  public async Task<IEnumerable<Sale>> Get() =>
      await _context.Sales.ToListAsync();

  public async Task<Sale> GetById(int id) =>
      await _context.Sales.FindAsync(id);

  public async Task save() =>
      await _context.SaveChangesAsync();

  public void Update(Sale entity)
  {
    _context.Sales.Attach(entity);
    _context.Sales.Entry(entity).State = EntityState.Modified;
  }
}

