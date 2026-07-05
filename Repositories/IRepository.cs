using System.Collections.Generic;

namespace LibraryApp.Repositories
{
    public interface IRepository<T>
    {
        T? GetById(int id);
        IEnumerable<T> GetAll();
        int Add(T entity);
        bool Update(T entity);
        bool Delete(int id);
    }
}