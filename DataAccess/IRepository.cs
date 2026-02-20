using System;
namespace DataAccess
{
    public interface IRepository<T>
    {
        //CRUD
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(string id);
        Task AddAsync(T entity);
        Task DeleteAsync(string id);
    }
}
