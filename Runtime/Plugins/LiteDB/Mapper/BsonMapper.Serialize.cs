using Origine.BGDatabase;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Origine.LiteDB
{
    public partial class BsonMapper
    {
        /// <summary>
        /// Serialize a entity class to BsonDocument
        /// </summary>
        public virtual BsonDocument ToDocument(Type type, object entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            // if object is BsonDocument, just return them
            if (entity is BsonDocument document) return document;

            return Serialize(type, entity, 0).AsDocument;
        }

        /// <summary>
        /// Serialize a entity class to BsonDocument
        /// </summary>
        public virtual BsonDocument ToDocument<T>(T entity)
        {
            return ToDocument(typeof(T), entity);
        }

        internal BsonValue Serialize(Type type, object obj, int depth)
        {
            if (++depth > MAX_DEPTH)
                throw UltraLiteException.DocumentMaxDepth(MAX_DEPTH, type);

            if (obj == null)
                return BsonValue.Null;


            // if is already a bson value
            if (obj is BsonValue bv)
                return new BsonValue(bv);

            // test string - mapper has some special options
            else if (obj is string strObj)
            {
                var str = TrimWhitespace ? strObj.Trim() : strObj;

                if (EmptyStringToNull && str.Length == 0)
                {
                    return BsonValue.Null;
                }
                else
                {
                    return new BsonValue(str);
                }
            }
            // basic Bson data types (cast datatype for better performance optimization)
            else if (obj is int v) return new BsonValue(v);
            else if (obj is long v1) return new BsonValue(v1);
            else if (obj is double v2) return new BsonValue(v2);
            else if (obj is decimal v3) return new BsonValue(v3);
            else if (obj is byte[] v4) return new BsonValue(v4);
            else if (obj is ObjectId id) return new BsonValue(id);
            else if (obj is Guid guid) return new BsonValue(guid);
            else if (obj is BGId id1) return new BsonValue(id1);
            else if (obj is bool v5) return new BsonValue(v5);
            else if (obj is DateTime time) return new BsonValue(time);
            // basic .net type to convert to bson
            else if (obj is short || obj is ushort || obj is byte || obj is sbyte || obj is Enum)
            {
                return new BsonValue(Convert.ToInt32(obj));
            }
            else if (obj is uint)
            {
                return new BsonValue(Convert.ToInt64(obj));
            }
            else if (obj is ulong)
            {
                var ulng = ((ulong)obj);
                var lng = unchecked((long)ulng);

                return new BsonValue(lng);
            }
            else if (obj is float)
            {
                return new BsonValue(Convert.ToDouble(obj));
            }
            else if (obj is char || obj is Enum)
            {
                return new BsonValue(obj.ToString());
            }
            // check if is a custom type
            else if (_customSerializer.TryGetValue(type, out Func<object, BsonValue> custom) || _customSerializer.TryGetValue(obj.GetType(), out custom))
            {
                return custom(obj);
            }
            // for dictionary
            else if (obj is IDictionary)
            {
                // when you are converting Dictionary<string, object>
                if (type == typeof(object))
                {
                    type = obj.GetType();
                }

                var itemType = type.GetTypeInfo().GetGenericArguments()[1];

                return SerializeDictionary(itemType, obj as IDictionary, depth);
            }
            // check if is a list or array
            else if (obj is IEnumerable)
            {
                return SerializeArray(Reflection.GetListItemType(obj.GetType()), obj as IEnumerable, depth);
            }
            // otherwise serialize as a plain object
            else
            {
                return SerializeObject(type, obj, depth);
            }
        }

        private BsonArray SerializeArray(Type type, IEnumerable array, int depth)
        {
            var arr = new BsonArray();

            foreach (var item in array)
            {
                arr.Add(Serialize(type, item, depth));
            }

            return arr;
        }

        private BsonDocument SerializeDictionary(Type type, IDictionary dict, int depth)
        {
            var o = new BsonDocument();

            foreach (var key in dict.Keys)
            {
                var value = dict[key];

                o.RawValue[key.ToString()] = Serialize(type, value, depth);
            }

            return o;
        }

        public BsonDocument SerializeObject(Type type, object obj, int depth)
        {
            var o = new BsonDocument();
            var t = obj.GetType();
            var entity = GetEntityMapper(t);
            var dict = o.RawValue;

            // adding _type only where property Type is not same as object instance type
            if (type != t)
            {
                dict["_type"] = new BsonValue(t.FullName + ", " + t.GetTypeInfo().Assembly.GetName().Name);
            }

            foreach (var member in entity.Members.Where(x => x.Getter != null))
            {
                // get member value
                var value = member.Getter(obj);

                if (value == null && SerializeNullValues == false && member.FieldName != "_id") continue;

                // if member has a custom serialization, use it
                if (member.Serialize != null)
                {
                    dict[member.FieldName] = member.Serialize(value, this);
                }
                else
                {
                    dict[member.FieldName] = Serialize(member.DataType, value, depth);
                }
            }

            return o;
        }
    }
}