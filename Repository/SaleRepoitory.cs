using System;
using Backend.Models;

namespace Backend.Repository;

public class SaleRepoitory : IRepository<Sale>
{


    
    private StoreContext _context;
    public SaleRepoitory(StoreContext context)
    {
        _context = context;
    }
//----------------------------------------------------//

  public async Task Add(Sale entity) =>
    await _context.Sale.AddAsync(entity);
    

    public void Delete(Sale entity)=>
    _context.Sale.Remove(entity);

    public async Task<IEnumerable<Sale>> Get() =>
    await _context.Sale.ToListAsync();


    public async Task<Sale> GetById(int id) => 
    await _context.sale.FindAsync(id);

    public async Task save()=>
    await _context.SaveChangesAsync();

    public void Update(Sale entity)
    {
      _context.sale.Attach(entity);
      _context.sale.Entry(entity).State = EntityState.Modified;
    }

}
