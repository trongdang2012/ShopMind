using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ShopMind.Data;
using ShopMind.Repositories.Interfaces;

namespace ShopMind.Repositories.Implementations;

/// <summary>
/// Cài đặt chuẩn của Generic Repository thao tác với ApplicationDbContext.
/// Các Repository chuyên biệt (như ProductRepository, OrderRepository) có thể kế thừa lớp này để đỡ viết lại CRUD cơ bản.
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<List<T>> GetAllAsync()
        => await _dbSet.AsNoTracking().ToListAsync();

    public virtual async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.AsNoTracking().Where(predicate).ToListAsync();

    public virtual async Task<T?> GetByIdAsync(object id)
        => await _dbSet.FindAsync(id);

    public virtual async Task AddAsync(T entity)
        => await _dbSet.AddAsync(entity);

    public virtual void Update(T entity)
        => _dbSet.Update(entity);

    public virtual void Remove(T entity)
        => _dbSet.Remove(entity);

    public virtual async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();
}
