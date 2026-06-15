using System.Linq.Expressions;
using POS.Domain.Entities;

namespace POS.Infraestructure.Persistences.Interfaces
{
    public interface IGenericRespository<T> where T : BaseEntity
    {
        Task<bool> RegisterAsync(T entity);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<bool> EditAsync(T entity);
        Task<bool> RemoveAsync(int id);
        IQueryable<T> GetEntityQuery(Expression<Func<T, bool>>? filters = null);
        IQueryable<T> GetAllQueryable();
    }
}
