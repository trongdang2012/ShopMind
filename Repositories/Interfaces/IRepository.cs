using System.Linq.Expressions;

namespace ShopMind.Repositories.Interfaces;

/// <summary>
/// Interface Generic Repository dùng chung cho các bảng cơ bản.
/// Vì sao dùng Repository? Để tách biệt code truy vấn EF Core/SQL ra khỏi tầng Service.
/// Khi vấn đáp: Controller KHÔNG gọi trực tiếp DbContext mà đi qua Service -> Repository -> DbContext.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<T?> GetByIdAsync(object id);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task<int> SaveChangesAsync();
}
