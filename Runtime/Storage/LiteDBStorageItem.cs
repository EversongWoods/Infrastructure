using Newtonsoft.Json;

using Origine.LiteDB;
using UnityEngine;
using System;
using System.Linq;

namespace Origine
{
    public class LiteDBStorageItem<T> : ILiteDbStorage, IStorageItem<T> where T : new()
    {
        public class DataItem
        {
            public ObjectId Id { get; set; }
            public string Key { get; set; }
            public string Json { get; set; }
        }

        public string Key { get; private set; }
        public bool IsNullOrEmpty
        {
            get
            {
                var doc = _collection.FindOne(_filter);
                return doc == null || string.IsNullOrWhiteSpace(doc.Json);
            }
        }

        public const string TableName = "UserData";
        private UltraLiteDatabase _database;
        private UltraLiteCollection<DataItem> _collection;
        private readonly Query _filter;
        private readonly JsonSerializerSettings serializerSettings = new JsonSerializerSettings()
        {
            TypeNameHandling = TypeNameHandling.All,
            NullValueHandling = NullValueHandling.Ignore,
            TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full
        };

        private bool _isDirty = false;

        public LiteDBStorageItem(UltraLiteDatabase db, string key)
        {
            Key = key;
            _filter = Query.EQ("Key", new BsonValue(key));
            UpdateDatabase(db);
        }

        private T data;
        public T Value
        {
            get
            {
                if (_isDirty)
                    RefreshData();
                return data;
            }
            set
            {
                data = value;
                Save();
            }
        }

        private void RefreshData()
        {
            var doc = GetOrCreateItem();
            if (!string.IsNullOrWhiteSpace(doc.Json))
                data = JsonConvert.DeserializeObject<T>(doc.Json, serializerSettings);
            _isDirty = false;
        }

        private DataItem GetOrCreateItem()
        {
            var doc = _collection.FindOne(_filter);
            if (doc == null)
            {
                doc = new DataItem { Key = Key };
                _collection.Insert(doc);
            }
            return doc;
        }

        public void UpdateDatabase(UltraLiteDatabase db)
        {
            _database = db;
            _collection = _database.GetCollection<DataItem>(TableName);
            _collection.EnsureIndex(nameof(DataItem.Key), true);
            _isDirty = true;
            RefreshData();
        }

        public string ToJson() => JsonConvert.SerializeObject(Value);

        public void FromJson(string json)
        {
            try
            {
                Value = JsonConvert.DeserializeObject<T>(json, serializerSettings);
            }
            catch (Exception exc)
            {
                Debug.LogError($"StorageItem= {Key}, FromJson={json} error , {exc}");
                throw exc;
            }
        }

        public void Save()
        {
            if (_isDirty)
                RefreshData();

            var doc = GetOrCreateItem();
            doc.Json = JsonConvert.SerializeObject(data);
            _collection.Update(doc);
        }

        public void Clear() => _collection.Delete(_filter);
    }
}