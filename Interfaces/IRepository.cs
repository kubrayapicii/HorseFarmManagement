using HorseFarmManagement.Models;

namespace HorseFarmManagement.Interfaces;

public interface IRepository<T> where T : BaseEntity
{
    void Add(T entity);
    List<T> GetAll();
    T? GetById(int id);
    bool Remove(int id);
    

}
