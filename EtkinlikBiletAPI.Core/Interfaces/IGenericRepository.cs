using System.Linq.Expressions;

namespace EtkinlikBiletAPI.Core.Interfaces

  {
    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        IQueryable<T> Where(Expression<Func<T, bool>> expression);
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
        Task<bool> AnyAsync(Expression<Func<T, bool>> expression);
        Task AddRangeAsync(IEnumerable<T> entities); 
        void RemoveRange(IEnumerable<T> entities); 
        IQueryable<T> GetAll();

    }
    
    
    }
    
