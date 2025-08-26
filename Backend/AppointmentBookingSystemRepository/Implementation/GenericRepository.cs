using System.Linq.Expressions;
using AppointmentBookingSystemCore.Interface;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystemRepository.Interface;

public class GenericRepository<T> : IRepository<T> where T : class, IBase
{
    protected readonly AppointmentBookingSystemDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(AppointmentBookingSystemDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task<T> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _dbSet.Where(db => !db.IsDeleted).ToListAsync();
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }
}
