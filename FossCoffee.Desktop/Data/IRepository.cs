using System.Collections.Generic;

namespace FossCoffee.Data
{
    public interface IRepository<T>
    {
        List<T> Search(string text);
        T GetById(int id);
        void Add(T item);
        void Update(T item);
        void Delete(int id);
    }
}
