using System.Linq.Expressions;

namespace DataAccess.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task<bool> ExistsAsync(int id);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<int> CountAsync();
    Task<List<T>> GetPagedAsync(int pageNumber, int pageSize);
    Task<List<T>> GetPagedAsync(int pageNumber, int pageSize, Expression<Func<T, bool>> predicate);
    Task<List<T>> GetPagedAsync(int pageNumber, int pageSize, Expression<Func<T, bool>> predicate, Expression<Func<T, object>> orderBy);
    Task<List<T>> GetPagedAsync(int pageNumber, int pageSize, Expression<Func<T, bool>> predicate, Expression<Func<T, object>> orderBy, bool ascending);
    Task<List<T>> FilterAsync(Expression<Func<T, bool>> predicate);
    Task<List<T>> FilterAsync(Expression<Func<T, bool>> predicate, Expression<Func<T, object>> orderBy);
    Task<List<T>> SortingAsync(Expression<Func<T, object>> orderBy);
    Task<List<T>> SortingAsync(Expression<Func<T, object>> orderBy, bool ascending);
    Task<List<T>> GetAllIncludingAsync(params Expression<Func<T, object>>[] includeProperties);
    Task<List<T>> GetAllIncludingAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includeProperties);
    Task<T> GetByIdIncludingAsync(int id, params Expression<Func<T, object>>[] includeProperties);
    Task<List<T>> GetPagedIncludingAsync(int pageNumber, int pageSize, params Expression<Func<T, object>>[] includeProperties);
    Task<int> SaveChangesAsync();
}
