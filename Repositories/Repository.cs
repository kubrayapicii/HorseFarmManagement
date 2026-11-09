using System;
using System.Runtime.CompilerServices;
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
    public T? GetById(int id)
    {
        foreach (T item in _items)
        {
            if (item.Id == id)
            {
                return item;
            }
        }
        return null;
    }
    public bool Remove(int id)
    {
        T? entity = GetById(id);

        if (entity == null)
        {
            return false;
        }
        _items.Remove(entity);
        return true;

    }
}
