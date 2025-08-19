using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using Origine.LiteDB;

namespace Origine
{
    /// <summary>
    /// 存储项，对象以JSON形式保存到单个记录中
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IStorageItem<T> where T : new()
    {
        bool IsNullOrEmpty { get; }
        T Value { get; set; }

        void Save();
        void Clear();
    }

    /// <summary>
    /// 存储表，每个类型的对象集合保存到单独的表中
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IStorageSets<T> where T : new()
    {
        bool IsEmpty { get; }

        int Count();
        int Count(Query query);

        bool Exists(Query query);
        bool Exists(string property, object value);
        bool Exists<Tkey>(Tkey key);

        bool AddOrUpdate(T item);
        int AddOrUpdate(IEnumerable<T> items);

        bool Delete<Tkey>(Tkey key);
        int Delete(string property, object value);
        int Delete(Query query);

        bool TryFind<TKey>(TKey key, out T doc);
        T Find(string property, object value);
        T Find(Query query);

        IEnumerable<T> FindAll(Predicate<T> predicate = null);
        IEnumerable<T> FindAll(string property, object value);
        IEnumerable<T> FindAll(Query query, int skip = 0, int limit = int.MaxValue);
    }
}
