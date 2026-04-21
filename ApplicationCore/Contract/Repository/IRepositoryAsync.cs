using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationCore.Contract.Repository
{
    public interface IRepositoryAsync<T> where T : class
    {
        Task<int>  InsertAsync(T entity);
        Task<int> UpdateAsync(T entity);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<int> DeleteAsync(int id);
    }
}
