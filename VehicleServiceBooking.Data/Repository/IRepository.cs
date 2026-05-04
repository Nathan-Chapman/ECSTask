using System.Linq.Expressions;

namespace VehicleServiceBooking.Data.Repository;

public interface IRepository<T> where T : class 
{
    Task<IEnumerable<T>> GetAllAsync(
        int page,
        int pageSize,
        Func<IQueryable<T>, IQueryable<T>>? includes = null,
        Expression<Func<T, bool>>? predicate = null);

    Task<T?> GetAsync(
        Expression<Func<T, bool>> predicate,
        Func<IQueryable<T>, IQueryable<T>>? includes = null);

    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

    Task<T> AddAsync(T entity);

    Task<T> UpdateAsync(T entity);

    Task DeleteAsync(T entity);
}