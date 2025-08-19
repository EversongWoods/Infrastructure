
using Origine.LiteDB;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

using UnityEngine;

namespace Origine
{
    public interface ILiteDbStorage
    {
        void UpdateDatabase(UltraLiteDatabase db);
    }

    /// <summary>
    /// 数据库存储表
    /// </summary>
    /// <typeparam name="T">数据类型, 必须包含一个名为 Id 的属性或者字段</typeparam>
    public class LiteDBStorageTable<T> : ILiteDbStorage, IStorageSets<T> where T : new()
    {
        private UltraLiteCollection<T> _collection;
        private MemberInfo _idMemberInfo;

        public LiteDBStorageTable(UltraLiteCollection<T> collection)
        {
            _collection = collection;
            Initialize();
        }

        private void Initialize()
        {
            if (_collection.EntityMapper.Id != null)
                _idMemberInfo = typeof(T).GetMember(_collection.EntityMapper.Id.MemberName).FirstOrDefault();
            else
                Debug.LogError($"无效的数据类型 {typeof(T)}, 该类型必须包含一个Id的属性或者字段");

            //建立索引
            foreach (var member in _collection.EntityMapper.Members)
            {
                if (!member.DataType.TryGetAttribute<BsonIndexAttribute>(out _)) continue;
                _collection.EnsureIndex(member.MemberName);
            }
        }

        public void UpdateDatabase(UltraLiteDatabase db)
        {
            _collection = db.GetCollection<T>();
            Initialize();
        }

        private bool IsKeyTypeValid(Type keyType) => _collection.EntityMapper.Id?.DataType == keyType;

        private BsonValue GetKey(T instance)
        {
            if (_idMemberInfo == null)
                return BsonValue.Null;

            if (_idMemberInfo is PropertyInfo propertyInfo)
                return BsonValue.FromObject(propertyInfo.GetValue(instance));

            if (_idMemberInfo is FieldInfo fieldInfo)
                return BsonValue.FromObject(fieldInfo.GetValue(instance));

            return BsonValue.Null;
        }

        public string GetPropertyInfo<TSource, TProperty>(Expression<Func<TSource, TProperty>> exp)
        {
            MemberExpression body = exp.Body as MemberExpression;

            if (body == null)
            {
                UnaryExpression ubody = (UnaryExpression)exp.Body;
                body = ubody.Operand as MemberExpression;
            }

            return body.Member.Name;
        }

        public bool IsEmpty => Count() == 0;

        public bool Exists(Query query) => _collection.Exists(query);
        public bool Exists<TKey>(TKey key) => _collection.Exists(Query.EQ("_id", BsonValue.FromObject(key)));
        public bool Exists(string property, object value) => _collection.Exists(Query.EQ(property, BsonValue.FromObject(value)));

        #region Count

        public int Count() => _collection.Count();
        public int Count(string property, object value) => _collection.Count(Query.EQ(property, BsonValue.FromObject(value)));
        public int Count(Query query) => _collection.Count(query);

        #endregion

        #region Add Or Update

        /// <summary>
        /// 添加或者更新单条数据
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool AddOrUpdate(T item)
        {
            var key = GetKey(item);
            if (key == BsonValue.Null) return false;
            return _collection.Upsert(key, item);
        }

        /// <summary>
        /// 添加或者更新多条数据
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public int AddOrUpdate(IEnumerable<T> items) => _collection.UpsertBulk(items);

        #endregion

        #region Delete 

        /// <summary>
        /// 删除单条数据
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Delete<TKey>(TKey key)
        {
            if (!IsKeyTypeValid(typeof(TKey)))
            {
                Debug.LogError($"在类型{typeof(T).Name}中, {typeof(T).Name}不是有效的Id类型!");
                return false;
            }
            var id = BsonValue.FromObject(key);
            return _collection.Delete(Query.EQ("_id", id)) > 0;
        }
        public int Delete(string property, object value) => _collection.Delete(Query.EQ(property, BsonValue.FromObject(value)));
        /// <summary>
        /// 删除多条数据
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public int Delete(Query query) => _collection.Delete(query);

        #endregion

        #region Find

        /// <summary>
        /// 通过Key获取单条数据
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool TryFind<TKey>(TKey key, out T doc)
        {
            doc = default;
            if (!IsKeyTypeValid(typeof(TKey)))
            {
                Debug.LogError($"在类型{typeof(T).Name}中, {typeof(TKey).Name}不是有效的Id类型!");
                return false;
            }
            var id = BsonValue.FromObject(key);
            doc = _collection.FindById(id);
            return doc != null;
        }

        /// <summary>
        /// 通过字段查找
        /// </summary>
        /// <param name="property"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public T Find(string property, object value)
        {
            var query = Query.EQ(property, BsonValue.FromObject(value));
            return _collection.FindOne(query);
        }

        /// <summary>
        /// 通过Query查找单条数据
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public T Find(Query query) => _collection.FindOne(query);

        /// <summary>
        /// 将所有数据都Dump到内存, 然后查找, 性能较差
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public IEnumerable<T> FindAll(Predicate<T> predicate = null)
        {
            foreach (var item in _collection.FindAll())
            {
                if (predicate != null && !predicate(item)) continue;
                yield return item;
            }
        }

        /// <summary>
        /// 通过字段过滤查找
        /// </summary>
        /// <param name="property"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public IEnumerable<T> FindAll(string property, object value) => _collection.Find(Query.EQ(property, BsonValue.FromObject(value)));

        /// <summary>
        /// 通过Query过滤查找
        /// </summary>
        /// <param name="query"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public IEnumerable<T> FindAll(Query query, int skip = 0, int limit = int.MaxValue) => _collection.Find(query, skip, limit);

        #endregion

    }
}