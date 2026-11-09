using System;
using HorseFarmManagement.Interfaces;
using HorseFarmManagement.Models;

namespace HorseFarmManagement.Repositories;

public class Repository<T> : IRepository<T> where T : BaseEntity
{
    private List<T> _items = new List<T>();
    private int _nextId = 1;
    public void Add(T entity)
    {
        entity.Id = _nextId;
        _nextId++;
        _items.Add(entity);
    }
    public List<T> GetAll()
    {
        return _items;
    }
}
